using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyProjectile : MonoBehaviour
{
    [SerializeField] private float speed = 14f;
    [SerializeField] private float lifeTime = 4f;

    private int damage;

    public void Launch(Vector2 direction, int damageAmount)
    {
        damage = damageAmount;
        GetComponent<Rigidbody2D>().linearVelocity = direction.normalized * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);

        Destroy(gameObject, lifeTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerHealth health = other.GetComponentInParent<PlayerHealth>();
        if (health != null)
        {
            health.TakeDamage(damage); // respeta la invulnerabilidad del dash
            Destroy(gameObject);
            return;
        }

        // Se destruye al chocar con paredes (colliders sólidos que no sean enemigos)
        if (!other.isTrigger && !other.CompareTag("Enemy")) Destroy(gameObject);
    }
}