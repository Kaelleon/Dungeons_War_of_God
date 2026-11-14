using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class AllyMinion : MonoBehaviour
{
    [Header("Estadísticas del Aliado")]
    public float moveSpeed = 5f;
    public int damage = 20;
    public float attackCooldown = 1f;
    public float attackRange = 1.5f;

    private Rigidbody2D rb;
    private Transform currentTarget;
    private float nextAttackTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Update()
    {
        FindClosestEnemy();

        if (currentTarget != null && Time.time >= nextAttackTime)
        {
            float distance = Vector2.Distance(transform.position, currentTarget.position);
            if (distance <= attackRange)
            {
                Attack();
            }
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
        Vector2 pushDirection = (currentTarget.position - transform.position).normalized;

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
