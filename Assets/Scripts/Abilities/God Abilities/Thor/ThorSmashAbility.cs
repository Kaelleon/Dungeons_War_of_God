using UnityEngine;

[CreateAssetMenu(fileName = "ThorSmash", menuName = "Game/Abilities/Thor Smash")]
public class ThorSmashAbility : AbilityLogic
{
    [Header("Impacto en Área (AoE)")]
    public int damage = 50;
    public float radius = 4f;
    public float knockbackMultiplier = 2f;

    [Header("Efecto visual")]
    public GameObject impactEffectPrefab; // Para poner partículas o un cráter
    public float effectLifetime = 1f;     // Segundos antes de destruir el efecto

    public override void Activate(Transform playerTransform)
    {
        int finalDamage = ScaleDamage(damage);

        // 1. Efecto visual (opcional), escalado para que cubra el área del golpe
        if (impactEffectPrefab != null)
        {
            GameObject fx = Instantiate(impactEffectPrefab, playerTransform.position, Quaternion.identity);
            fx.transform.localScale = Vector3.one * (radius * 2f);
            Destroy(fx, effectLifetime);
        }

        // 2. Detectar a todos los enemigos en el área
        bool hitAny = false;
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(playerTransform.position, radius);

        foreach (Collider2D hit in hitEnemies)
        {
            if (!hit.CompareTag("Enemy")) continue;

            IDamageable target = hit.GetComponent<IDamageable>();
            if (target == null) continue;

            Vector2 pushDirection = (hit.transform.position - playerTransform.position).normalized;
            target.TakeDamage(finalDamage, pushDirection * knockbackMultiplier);
            hitAny = true;
        }

        // 3. Congelación breve para dar peso al impacto
        if (hitAny) HitStop.Request(0.08f);
    }
}