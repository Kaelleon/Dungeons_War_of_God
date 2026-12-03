using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(EnemyAI))]
public class EnemyRangedAttack : MonoBehaviour
{
    [Header("Ataque")]
    [SerializeField] private EnemyProjectile projectilePrefab;
    [SerializeField] private Transform firePoint;            // opcional: si está vacío, dispara desde el centro
    [SerializeField] private float attackRange = 10f;
    [SerializeField] private float windupTime = 1f;          // tiempo apuntando
    [SerializeField] private float lockTime = 0.3f;          // en este último tramo la dirección ya no cambia
    [SerializeField] private float recoveryTime = 0.5f;
    [SerializeField] private float attackCooldown = 3f;

    [Header("Aviso visual y sonido (opcional)")]
    [SerializeField] private LineRenderer aimLine;           // línea fina que sigue al jugador
    [SerializeField] private AudioClip shootClip;

    public event Action OnAttackStarted;

    private EnemyAI ai;
    private float nextAttackTime;

    private void Awake()
    {
        ai = GetComponent<EnemyAI>();
        nextAttackTime = Time.time + UnityEngine.Random.Range(0.5f, attackCooldown);

        if (aimLine != null)
        {
            aimLine.useWorldSpace = true;
            aimLine.positionCount = 2;
            aimLine.enabled = false;
        }
    }

    private void OnDisable() => HideLine();

    private void Update()
    {
        if (ai.currentState != EnemyAI.EnemyState.Chasing || ai.target == null) return;
        if (!ShooterBase.AttacksEnabled) return;
        if (Time.time < nextAttackTime) return;

        float distance = Vector2.Distance(transform.position, ai.target.position);
        if (distance <= attackRange) StartCoroutine(AttackRoutine());
    }

    private IEnumerator AttackRoutine()
    {
        nextAttackTime = Time.time + attackCooldown;
        ai.BeginAttack();
        OnAttackStarted?.Invoke();

        Vector2 aim = DirectionToTarget();
        if (aimLine != null) aimLine.enabled = true;

        float t = 0f;
        while (t < windupTime)
        {
            // Si lo aturdieron o el jugador ya no existe, se cancela
            if (ai.currentState != EnemyAI.EnemyState.Attacking || ai.target == null)
            {
                HideLine();
                ai.EndAttack();
                yield break;
            }

            if (t < windupTime - lockTime) aim = DirectionToTarget(); // sigue al jugador hasta el último tramo
            UpdateLine(aim);

            t += Time.deltaTime;
            yield return null;
        }

        HideLine();
        Fire(aim);

        yield return new WaitForSeconds(recoveryTime);
        ai.EndAttack();
    }

    private void Fire(Vector2 aim)
    {
        if (projectilePrefab == null) return;

        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        EnemyProjectile projectile = Instantiate(projectilePrefab, origin, Quaternion.identity);
        projectile.Launch(aim, ai.damage);   // ai.damage ya incluye el escalado de dificultad

        AudioManager.PlaySfx(shootClip, 0.6f);
    }

    private Vector2 DirectionToTarget()
    {
        Vector2 d = (Vector2)ai.target.position - (Vector2)transform.position;
        return d.sqrMagnitude > 0.0001f ? d.normalized : Vector2.right;
    }

    private void UpdateLine(Vector2 aim)
    {
        if (aimLine == null) return;
        Vector3 origin = firePoint != null ? firePoint.position : transform.position;
        aimLine.SetPosition(0, origin);
        aimLine.SetPosition(1, origin + (Vector3)(aim * attackRange));
    }

    private void HideLine()
    {
        if (aimLine != null) aimLine.enabled = false;
    }
}