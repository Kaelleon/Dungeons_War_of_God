using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "AtaqueDistancia", menuName = "Habilidades/Ataque a Distancia Temporal")]
public class RangedAttackAbility : AbilityLogic
{
    [Header("Modo a Distancia")]
    public float duration = 5f;
    public int rangedDamage = 25;

    [Tooltip("Arrastra aquí el Prefab del proyectil (Bullet) que disparará (Rayo o Magia)")]
    public Bullet specialBulletPrefab;

    [Header("VFX")]
    public GameObject auraVfxPrefab;

    // El cooldown nunca puede ser menor que la duración: así no se pisan dos activaciones
    private void OnValidate()
    {
        if (cooldown < duration) cooldown = duration;
    }

    public override void Activate(Transform playerTransform)
    {
        playerTransform.GetComponent<MonoBehaviour>().StartCoroutine(RangedModeRoutine(playerTransform));
    }

    private IEnumerator RangedModeRoutine(Transform player)
    {
        ShootOnClick ranged = player.GetComponentInChildren<ShootOnClick>(true);
        if (ranged == null) yield break;

        // Valores originales del disparo, para devolverlos al terminar
        Bullet originalBullet = ranged.bulletPrefab;
        AttackStyleSwitcher.Apply(player, AttackStyle.Ranged);
        if (specialBulletPrefab != null) ranged.bulletPrefab = specialBulletPrefab;
        ranged.DamageOverride = rangedDamage;

        GameObject visual = null;
        if (auraVfxPrefab != null)
        {
            visual = Instantiate(auraVfxPrefab, player);
            visual.transform.localPosition = Vector3.zero;
        }

        ranged.DamageOverride = ScaleDamage(rangedDamage);

        yield return new WaitForSeconds(duration);


        ranged.bulletPrefab = originalBullet;
        ranged.DamageOverride = null;

        if (visual != null) Destroy(visual);

        CharacterData character = GameSession.SelectedCharacter;
        AttackStyle baseStyle = character != null ? character.attackStyle : AttackStyle.Melee;
        AttackStyleSwitcher.Apply(player, baseStyle);
    }
}