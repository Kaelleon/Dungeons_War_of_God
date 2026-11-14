using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "Hercules_H2_Escudo", menuName = "Habilidades/Hercules Escudo")]
public class HerculesShieldAbility : AbilityLogic
{
    public float duration = 4f;
    public GameObject shieldVisualPrefab; // Opcional: una burbuja dorada

    public override void Activate(Transform playerTransform)
    {
        playerTransform.GetComponent<MonoBehaviour>().StartCoroutine(ShieldRoutine(playerTransform));
    }

    private IEnumerator ShieldRoutine(Transform player)
    {
        PlayerHealth health = player.GetComponent<PlayerHealth>();
        if (health == null) yield break;

        health.IsInvulnerable = true;

        GameObject visual = null;
        if (shieldVisualPrefab != null)
        {
            visual = Instantiate(shieldVisualPrefab, player);
            visual.transform.localPosition = Vector3.zero;
        }

        yield return new WaitForSeconds(duration);

        health.IsInvulnerable = false;
        if (visual != null) Destroy(visual);
    }
}
