using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Loki_H3_Linaje", menuName = "Habilidades/Loki Linaje")]
public class LokiLineageAbility : AbilityLogic
{
    [Header("Invocación de Hijos")]
    public GameObject fenrirPrefab;
    public GameObject jormungandrPrefab;
    public float summonDuration = 8f;

    [Header("Boost de Veneno a Loki")]
    public float buffDuration = 6f;
    public float speedBoost = 1.6f;
    public int poisonExtraDamage = 15;

    [Header("VFX")]
    public GameObject auraVfxPrefab;

    public Vector3 auraOffset = new Vector3(0f, 0.8f, 0f);

    public override void Activate(Transform playerTransform)
    {
        GetRunner(playerTransform).StartCoroutine(LineageRoutine(playerTransform));
    }

    private IEnumerator LineageRoutine(Transform player)
    {
        // 1. Invocar a los aliados para pelear. 
        // (Nota: los prefabs de Fenrir y Jormungandr necesitarán su propio script 
        // de IA para perseguir y atacar enemigos, como un "AllyAI").
        if (fenrirPrefab != null)
        {
            GameObject fenrir = Instantiate(fenrirPrefab, player.position + Vector3.left * 1.5f, Quaternion.identity);
            AllyMinion m = fenrir.GetComponent<AllyMinion>();
            if (m != null) m.damage = ScaleDamage(m.damage);
            Destroy(fenrir, summonDuration);
        }

        if (jormungandrPrefab != null)
        {
            GameObject jormungandr = Instantiate(jormungandrPrefab, player.position + Vector3.right * 1.5f, Quaternion.identity);
            AllyMinion m = jormungandr.GetComponent<AllyMinion>();
            if (m != null) m.damage = ScaleDamage(m.damage);
            Destroy(jormungandr, summonDuration);
        }

        // 2. Aplicar el veneno y velocidad a la daga de Loki
        PlayerMovement move = player.GetComponent<PlayerMovement>();
        MeleeAttack melee = player.GetComponentInChildren<MeleeAttack>(true);

        int finalPoison = ScaleDamage(poisonExtraDamage);
        if (move != null) move.BuffSpeedBonus += speedBoost;
        if (melee != null) melee.BuffAttackDamage += finalPoison;

        GameObject visual = null;
        if (auraVfxPrefab != null)
        {
            visual = Instantiate(auraVfxPrefab, player);
            visual.transform.localPosition = auraOffset;
        }

        yield return new WaitForSeconds(buffDuration);

        if (visual != null) Destroy(visual);

        // 3. Quitar el veneno
        if (move != null) move.BuffSpeedBonus -= speedBoost;
        if (melee != null) melee.BuffAttackDamage -= finalPoison;
    }
}
