using System;
using UnityEngine;

public class BossHealth : MonoBehaviour, IDamageable
{
    [Header("Salud del Jefe")]
    public int maxHealth = 1500;

    [Header("Recompensas")]
    public GameObject rewardChestPrefab;

    [Header("Sonido (opcional)")]
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip deathClip;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public event Action<int, int> OnHealthChanged;
    public event Action OnDied;

    private int currentHealth;
    private ArcadeGameLoop gameLoop;

    private void Start()
    {
        currentHealth = maxHealth;
        gameLoop = FindFirstObjectByType<ArcadeGameLoop>();
    }

    public void TakeDamage(int damageAmount, Vector2 hitDirection)
    {
        // sin stun ni empuje, para darle peso al jefe
        currentHealth -= damageAmount;
        DamagePopup.Spawn(transform.position + Vector3.up * 1.2f, damageAmount);
        OnHealthChanged?.Invoke(Mathf.Max(0, currentHealth), maxHealth);

        if (currentHealth <= 0) Die();
        else AudioManager.PlaySfx(hitClip, 0.6f);
    }

    private void Die()
    {
        OnDied?.Invoke();
        AudioManager.PlaySfx(deathClip);
        HitStop.Request(0.15f);

        if (rewardChestPrefab != null)
            Instantiate(rewardChestPrefab, transform.position, Quaternion.identity);

        if (gameLoop != null) gameLoop.RegisterKill(true);
        Destroy(gameObject);
    }
}