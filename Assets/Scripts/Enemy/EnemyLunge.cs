using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyAI), typeof(Rigidbody2D))]
public class EnemyLunge : MonoBehaviour
{
    [Header("Embestida")]
    [SerializeField] private float minDistance = 2.5f;       // no se lanza si está más cerca (usa su golpe normal)
    [SerializeField] private float maxDistance = 5.5f;
    [SerializeField] private float windupTime = 0.35f;       // aviso: el jugador puede esquivar
    [SerializeField] private float lungeDuration = 0.3f;
    [SerializeField] private float lungeSpeedMultiplier = 3f; // multiplica su moveSpeed
    [SerializeField] private float hitRadius = 0.9f;
    [SerializeField] private float recoveryTime = 0.4f;
    [SerializeField] private float cooldown = 3.5f;

    [Header("Aviso visual (opcional)")]
    [SerializeField] private SpriteRenderer telegraphRenderer;
    [SerializeField] private Color telegraphColor = new Color(1f, 0.35f, 0.35f);

    private EnemyAI ai;
    private Rigidbody2D rb;
    private float nextLungeTime;
    private Color originalColor = Color.white;

    private void Awake()
    {
        ai = GetComponent<EnemyAI>();
        rb = GetComponent<Rigidbody2D>();
        if (telegraphRenderer == null) telegraphRenderer = GetComponentInChildren<SpriteRenderer>();
        if (telegraphRenderer != null) originalColor = telegraphRenderer.color;

        nextLungeTime = Time.time + Random.Range(0.5f, cooldown); // para que no se lancen todos a la vez
    }

    private void Update()
    {
        if (ai.currentState != EnemyAI.EnemyState.Chasing || ai.target == null) return;
        if (!ShooterBase.AttacksEnabled) return;
        if (Time.time < nextLungeTime) return;

        float distance = Vector2.Distance(transform.position, ai.target.position);
        if (distance >= minDistance && distance <= maxDistance) StartCoroutine(LungeRoutine());
    }

    private IEnumerator LungeRoutine()
    {
        nextLungeTime = Time.time + cooldown;
        ai.BeginAttack();                 // se planta mientras avisa
        SetTelegraph(true);

        yield return new WaitForSeconds(windupTime);
        SetTelegraph(false);

        // Si lo aturdieron durante el aviso, se cancela
        if (ai.currentState != EnemyAI.EnemyState.Attacking || ai.target == null) yield break;

        // La dirección se fija al final del aviso
        Vector2 direction = ((Vector2)ai.target.position - (Vector2)transform.position).normalized;
        ai.currentState = EnemyAI.EnemyState.Lunging;

        float t = 0f;
        while (t < lungeDuration && ai.currentState == EnemyAI.EnemyState.Lunging && ai.target != null)
        {
            rb.linearVelocity = direction * (ai.moveSpeed * lungeSpeedMultiplier);

            if (Vector2.Distance(transform.position, ai.target.position) <= hitRadius)
            {
                PlayerHealth health = ai.target.GetComponent<PlayerHealth>();
                if (health != null) health.TakeDamage(ai.damage); // respeta la invulnerabilidad del dash
                break;
            }

            t += Time.deltaTime;
            yield return null;
        }

        rb.linearVelocity = Vector2.zero;

        // Si lo aturdieron durante la embestida, no pisa el estado de aturdimiento
        if (ai.currentState != EnemyAI.EnemyState.Lunging) yield break;

        ai.BeginAttack();                 // pausa corta tras la embestida
        yield return new WaitForSeconds(recoveryTime);
        ai.EndAttack();
    }

    private void SetTelegraph(bool on)
    {
        if (telegraphRenderer != null) telegraphRenderer.color = on ? telegraphColor : originalColor;
    }
}