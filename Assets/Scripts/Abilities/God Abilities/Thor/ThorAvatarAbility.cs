using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Thor_H3_Avatar", menuName = "Habilidades/Thor Avatar")]
public class ThorAvatarAbility : AbilityLogic
{
    [Header("Relámpagos Individuales")]
    public float detectionRadius = 8f;
    public int lightningDamage = 40;
    [Tooltip("El efecto visual de un rayo vertical. Caerá uno por cada enemigo.")]
    public GameObject lightningStrikePrefab;

    [Header("Boost Temporal")]
    public float duration = 6f;
    public float speedMultiplierBoost = 1.5f;
    public float attackSpeedBoost = 1.5f;
    public int extraDamage = 20;

    [Header("VFX")]
    public GameObject auraVfxPrefab;

    public override void Activate(Transform playerTransform)
    {
        GetRunner(playerTransform).StartCoroutine(AvatarRoutine(playerTransform));
    }

    private IEnumerator AvatarRoutine(Transform player)
    {
        int finalLightning = ScaleDamage(lightningDamage);
        int finalExtraDamage = ScaleDamage(extraDamage);

        // 1. Rastrear enemigos y lanzarles un rayo a cada uno
        Collider2D[] hits = Physics2D.OverlapCircleAll(player.position, detectionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                // Generar el visual del rayo exactamente donde está el enemigo
                if (lightningStrikePrefab != null)
                {
                    Destroy(Instantiate(lightningStrikePrefab, hit.transform.position, Quaternion.identity), 1f);
                }

                // Aplicar el daño directo
                hit.GetComponent<EnemyHealth>()?.TakeDamage(finalLightning, Vector2.zero);
                hit.GetComponent<BossHealth>()?.TakeDamage(finalLightning, Vector2.zero);
            }
        }

        // 2. Aplicar los Boosts a Thor
        PlayerMovement move = player.GetComponent<PlayerMovement>();
        MeleeAttack melee = player.GetComponentInChildren<MeleeAttack>(true);

        if (move != null) move.BuffSpeedBonus += speedMultiplierBoost;
        if (melee != null)
        {
            melee.BuffAttackSpeedMultiplier += attackSpeedBoost;
            melee.BuffAttackDamage += finalExtraDamage;
        }

        GameObject visual = null;
        if (auraVfxPrefab != null)
        {
            visual = Instantiate(auraVfxPrefab, player);
            visual.transform.localPosition = Vector3.zero;
        }

        yield return new WaitForSeconds(duration);

        if (visual != null) Destroy(visual);

        // 3. Revertir los Boosts
        if (move != null) move.BuffSpeedBonus -= speedMultiplierBoost;
        if (melee != null)
        {
            melee.BuffAttackSpeedMultiplier -= attackSpeedBoost;
            melee.BuffAttackDamage -= finalExtraDamage;
        }
    }
}
