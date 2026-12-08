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

    [Header("Sonido")]
    public AudioClip shootClip;

    // El cooldown nunca puede ser menor que la duración: así no se pisan dos activaciones
    private void OnValidate()
    {
        if (cooldown < duration) cooldown = duration;
    }

    public override void Activate(Transform playerTransform)
    {
        //playerTransform.GetComponent<MonoBehaviour>().StartCoroutine(RangedModeRoutine(playerTransform));
        GetRunner(playerTransform).StartCoroutine(RangedModeRoutine(playerTransform));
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
        ranged.ShootClipOverride = shootClip;

        yield return new WaitForSeconds(duration);

        ranged.bulletPrefab = originalBullet;
        ranged.DamageOverride = null;
        ranged.ShootClipOverride = null;

        CharacterData character = GameSession.SelectedCharacter;
        AttackStyle baseStyle = character != null ? character.attackStyle : AttackStyle.Melee;
        AttackStyleSwitcher.Apply(player, baseStyle);
    }
}