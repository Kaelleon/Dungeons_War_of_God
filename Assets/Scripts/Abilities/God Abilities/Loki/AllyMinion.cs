using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AllyMinion : MonoBehaviour
{
    [Header("Estadísticas del Aliado")]
    public float moveSpeed = 5f;
    public int damage = 20;
    public float attackCooldown = 1f;
    public float attackRange = 1.5f;

    [Header("Animación y VFX")]
    public bool spriteFacesRight = true;
    public GameObject attackVfxPrefab;
    public float vfxDuration = 0.3f;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    private Transform currentTarget;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponentInChildren<Animator>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        FindClosestEnemy();

        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetFloat(SpeedHash, rb.linearVelocity.magnitude);

        if (currentTarget != null && Time.time >= nextAttackTime)
        {
            if (spriteRenderer != null)
            {
                float dx = currentTarget.position.x - transform.position.x;
                if (Mathf.Abs(dx) > 0.05f) spriteRenderer.flipX = (dx > 0f) != spriteFacesRight;
            }

            if (Time.time >= nextAttackTime && Vector2.Distance(transform.position, currentTarget.position) <= attackRange) Attack();
        }
    }

    private void FixedUpdate()
    {
        if (currentTarget != null)
        {
            Vector2 direction = (currentTarget.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero; // Si no hay enemigos cerca, se queda quieto
        }
    }

    private void FindClosestEnemy()
    {
        // Si el objetivo actual se murió o desapareció, limpiamos la variable
        if (currentTarget != null && !currentTarget.gameObject.activeInHierarchy)
            currentTarget = null;

        // Si ya tenemos a quién morder, no buscamos otro
        if (currentTarget != null) return;

        // Buscar al enemigo más cercano
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        float closestDistance = float.MaxValue;

        foreach (GameObject enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                currentTarget = enemy.transform;
            }
        }
    }

    private void Attack()
    {
        nextAttackTime = Time.time + attackCooldown;
        if (animator != null && animator.runtimeAnimatorController != null)
            animator.SetTrigger(AttackHash);

        Vector2 pushDirection = (currentTarget.position - transform.position).normalized;

        if (attackVfxPrefab != null)
        {
            float angle = Mathf.Atan2(pushDirection.y, pushDirection.x) * Mathf.Rad2Deg;
            GameObject vfx = Instantiate(attackVfxPrefab, currentTarget.position, Quaternion.Euler(0f, 0f, angle));
            SpriteRenderer sr = vfx.GetComponentInChildren<SpriteRenderer>();
            if (sr != null && pushDirection.x < 0f) sr.flipY = true;
            Destroy(vfx, vfxDuration);
        }

        // Dañar a un enemigo normal
        EnemyHealth enemyHealth = currentTarget.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            enemyHealth.TakeDamage(damage, pushDirection * 3f);
        }

        // Dañar al Jefe
        BossHealth bossHealth = currentTarget.GetComponent<BossHealth>();
        if (bossHealth != null)
        {
            bossHealth.TakeDamage(damage, pushDirection);
        }
    }
}
