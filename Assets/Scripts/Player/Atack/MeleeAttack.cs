using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Ataque cuerpo a cuerpo del jugador: apunta con el mouse y, mientras mantiene el click,
// ataca en esa dirección cada "attackCooldown" segundos.
public class MeleeAttack : MonoBehaviour
{
    [Header("Ataque")]
    [SerializeField] private float attackCooldown = 0.5f;              // segundos entre ataques
    [SerializeField] private float attackRange = 1.6f;                 // alcance desde el centro del jugador
    [SerializeField, Range(10f, 360f)] private float attackArc = 120f; // ángulo del golpe (grados)
    [SerializeField] private float hitDelay = 0f;                      // retraso entre iniciar el ataque y aplicar el daño (para la animación)

    [Header("VFX de ataque (opcional)")]
    [SerializeField] private GameObject attackVfxPrefab;
    [SerializeField] private float vfxDistance = 1.2f;
    [SerializeField] private float vfxDuration = 0.3f;
    [SerializeField] private bool rotateVfx = true;

    public GameObject AttackVfxPrefab { get => attackVfxPrefab; set => attackVfxPrefab = value; }

    public float BaseAttackSpeedMultiplier { get; set; } = 1f;
    public float BuffAttackSpeedMultiplier { get; set; } = 0f;
    public float AttackSpeedMultiplier => Mathf.Max(0.1f, BaseAttackSpeedMultiplier + BuffAttackSpeedMultiplier);
    public int BaseAttackDamage { get; set; } = 10;
    public int BuffAttackDamage { get; set; } = 0;
    public int AttackDamage => Mathf.Max(1, BaseAttackDamage + BuffAttackDamage);

    // Ganchos para conectar animación y sonido más adelante
    public event Action<Vector2> OnAttackStarted;   // dirección del golpe
    public event Action<int> OnAttackHit;           // cantidad de enemigos golpeados

    private PlayerMovement movement;
    private float nextAttackTime;
    private Vector2 aimDirection = Vector2.right;
    private readonly HashSet<GameObject> hitThisSwing = new HashSet<GameObject>();
    public float HitDelay { get => hitDelay; set => hitDelay = value; }

    private void Awake()
    {
        movement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Mouse.current == null || Camera.main == null) return;

        aimDirection = GetMouseDirection();

        if (!ShooterBase.AttacksEnabled) return;              // intro, pausa y Game Over
        if (movement != null && !movement.CanMove) return;    // también bloquea el ataque durante el dash

        // isPressed: mantener el click ataca de forma continua (usa wasPressedThisFrame para un golpe por click)
        if (Mouse.current.leftButton.isPressed && Time.time >= nextAttackTime)
            StartAttack(aimDirection);
    }

    private void StartAttack(Vector2 direction)
    {
        nextAttackTime = Time.time + attackCooldown / Mathf.Max(0.1f, AttackSpeedMultiplier);
        OnAttackStarted?.Invoke(direction);

        float scaledDelay = hitDelay / Mathf.Max(0.1f, AttackSpeedMultiplier); // la animación también se acelera
        if (scaledDelay <= 0f) ApplyHit(direction);
        else StartCoroutine(HitAfterDelay(direction, scaledDelay));
    }

    private IEnumerator HitAfterDelay(Vector2 direction, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (!ShooterBase.AttacksEnabled) yield break;
        ApplyHit(direction);
    }

    private void ApplyHit(Vector2 direction)
    {
        SpawnAttackVfx(direction);
        Vector2 origin = transform.position;
        hitThisSwing.Clear();
        int enemiesHit = 0;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(origin, attackRange))
        {
            if (!hit.CompareTag("Enemy")) continue;

            // Un enemigo cuenta una sola vez por golpe, aunque tenga varios colliders
            GameObject enemy = hit.attachedRigidbody != null ? hit.attachedRigidbody.gameObject : hit.gameObject;
            if (!hitThisSwing.Add(enemy)) continue;

            // Se usa el punto más cercano del collider, así un jefe grande también entra en el arco
            Vector2 toEnemy = hit.ClosestPoint(origin) - origin;
            if (toEnemy.sqrMagnitude > 0.0001f && Vector2.Angle(direction, toEnemy) > attackArc * 0.5f) continue;

            Vector2 knockbackDir = (Vector2)enemy.transform.position - origin;
            knockbackDir = knockbackDir.sqrMagnitude > 0.0001f ? knockbackDir.normalized : direction;

            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(AttackDamage, knockbackDir);
                ItemEffects.OnPlayerHit(enemy);
                enemiesHit++;
                continue;
            }

            BossHealth boss = enemy.GetComponent<BossHealth>();
            if (boss != null)
            {
                boss.TakeDamage(AttackDamage, knockbackDir);
                ItemEffects.OnPlayerHit(enemy);
                enemiesHit++;
            }
        }

        OnAttackHit?.Invoke(enemiesHit);
    }

    private void SpawnAttackVfx(Vector2 direction)
    {
        if (attackVfxPrefab == null) return;

        Vector3 spawnPos = transform.position + (Vector3)(direction * vfxDistance);
        Quaternion rotation = rotateVfx
            ? Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg)
            : Quaternion.identity;

        GameObject vfx = Instantiate(attackVfxPrefab, spawnPos, rotation);

        SpriteRenderer sr = vfx.GetComponentInChildren<SpriteRenderer>();
        if (sr != null && direction.x < 0f)
        {
            if (rotateVfx) sr.flipY = true;
            else sr.flipX = true;
        }

        Destroy(vfx, vfxDuration);
    }

    private Vector2 GetMouseDirection()
    {
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 dir = (Vector2)mouseWorld - (Vector2)transform.position;
        return dir.sqrMagnitude > 0.0001f ? dir.normalized : Vector2.right;
    }

    // Muestra el alcance y el arco en el editor (sigue al mouse en Play)
    private void OnDrawGizmosSelected()
    {
        Vector2 dir = Application.isPlaying ? aimDirection : Vector2.right;
        float baseAngle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        Vector3 p = transform.position;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(p, attackRange);
        Gizmos.DrawLine(p, p + Quaternion.Euler(0, 0, baseAngle + attackArc * 0.5f) * Vector3.right * attackRange);
        Gizmos.DrawLine(p, p + Quaternion.Euler(0, 0, baseAngle - attackArc * 0.5f) * Vector3.right * attackRange);
    }
}