using UnityEngine;

public class EnemyHealth : MonoBehaviour, IDamageable, IEffectDamageable
{
    [Header("Salud")]
    public int maxHealth = 30;
    public bool isBoss = false;

    [Header("Efectos de Impacto")]
    public float stunDuration = 0.2f;
    public float knockbackForce = 5f;

    [Header("Sonido (opcional)")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip deathClip;

    private int currentHealth;
    private ArcadeGameLoop gameLoop;
    private EnemyAI ai;

    void Start()
    {
        currentHealth = maxHealth;
        gameLoop = FindFirstObjectByType<ArcadeGameLoop>();
        ai = GetComponent<EnemyAI>();
    }

    public void TakeDamage(int damageAmount, Vector2 hitDirection)
    {
        if (currentHealth <= 0) return;
        if (ai != null && ai.currentState == EnemyAI.EnemyState.Spawning) return;

        currentHealth -= damageAmount;
        DamagePopup.Spawn(transform.position + Vector3.up * 0.8f, damageAmount);

        if (currentHealth <= 0) Die();
        else
        {
            AudioManager.PlaySfx(hitClip, 0.6f);
            if (ai != null) ai.ApplyStun(stunDuration, hitDirection * knockbackForce);
        }
    }

    public void TakeEffectDamage(int amount, Color popupColor)
    {
        if (currentHealth <= 0) return;
        if (ai != null && ai.currentState == EnemyAI.EnemyState.Spawning) return;

        currentHealth -= amount;
        DamagePopup.Spawn(transform.position + Vector3.up * 0.8f, amount, popupColor);

        if (currentHealth <= 0) Die(); // sin aturdimiento ni empuje
    }

    public void Die()
    {
        AudioManager.PlaySfx(deathClip, 0.7f);
        if (gameLoop != null) gameLoop.RegisterKill(isBoss);
        Destroy(gameObject);
    }
}