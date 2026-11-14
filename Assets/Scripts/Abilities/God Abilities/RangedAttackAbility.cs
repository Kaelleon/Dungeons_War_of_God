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

    public override void Activate(Transform playerTransform)
    {
        playerTransform.GetComponent<MonoBehaviour>().StartCoroutine(RangedModeRoutine(playerTransform));
    }

    private IEnumerator RangedModeRoutine(Transform player)
    {
        MeleeAttack melee = player.GetComponentInChildren<MeleeAttack>(true);
        ShootOnClick ranged = player.GetComponentInChildren<ShootOnClick>(true);

        if (melee != null || ranged == null) yield break;
        
        Bullet originalBullet = ranged.bulletPrefab;

        melee.enabled = false;
        ranged.enabled = true;

        if (specialBulletPrefab != null) ranged.bulletPrefab = specialBulletPrefab;
        ranged.AttackDamage = rangedDamage;

        yield return new WaitForSeconds(duration);

        ranged.enabled = false;
        melee.enabled = true;

        if (originalBullet != null) ranged.bulletPrefab = originalBullet;

    }
}
