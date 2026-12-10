using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Hercules_H3_Colera", menuName = "Habilidades/Hercules Colera")]
public class HerculesFrenzyAbility : AbilityLogic
{
    public float duration = 5f;
    public int extraDamage = 35;
    public float attackSpeedBoost = 2f;
    // La resistencia extrema se simulará curando un poco o dando inmunidad parcial, 
    // pero como ya tiene el escudo, le daremos pura agresividad.

    [Header("VFX")]
    public GameObject auraVfxPrefab;

    public override void Activate(Transform playerTransform)
    {
        playerTransform.GetComponent<MonoBehaviour>().StartCoroutine(FrenzyRoutine(playerTransform));
    }

    private IEnumerator FrenzyRoutine(Transform player)
    {
        MeleeAttack melee = player.GetComponentInChildren<MeleeAttack>(true);
        if (melee == null) yield break;

        int finalExtraDamage = ScaleDamage(extraDamage);
        melee.BuffAttackDamage += finalExtraDamage;
        melee.BuffAttackSpeedMultiplier += attackSpeedBoost;

        GameObject visual = null;
        if (auraVfxPrefab != null)
        {
            visual = Instantiate(auraVfxPrefab, player);
            visual.transform.localPosition = Vector3.zero;
        }

        yield return new WaitForSeconds(duration);

        melee.BuffAttackDamage -= finalExtraDamage;
        melee.BuffAttackSpeedMultiplier -= attackSpeedBoost;

        if (visual != null) Destroy(visual);
    }
}
