using UnityEngine;
using UnityEngine.InputSystem;

public abstract class ShooterBase : MonoBehaviour
{
    [Header("Disparo")]
    [SerializeField] public Bullet bulletPrefab;
    [SerializeField] protected Transform firePoint;
    [SerializeField] protected float fireRate = 0.3f; // segundos entre disparos
    [SerializeField] protected AudioClip defaultShootClip;

    private float nextFireTime;

    public static bool AttacksEnabled = true;
    public int BaseAttackDamage { get; set; } = 10;
    public int BuffAttackDamage { get; set; } = 0;
    public int? DamageOverride { get; set; } = null;   // lo usa RangedAttackAbility
    public int AttackDamage => DamageOverride ?? Mathf.Max(1, BaseAttackDamage + BuffAttackDamage);
    public AudioClip ShootClipOverride { get; set; }

    public float BaseAttackSpeedMultiplier { get; set; } = 1f;
    public float BuffAttackSpeedMultiplier { get; set; } = 0f;
    public float AttackSpeedMultiplier => Mathf.Max(0.1f, BaseAttackSpeedMultiplier + BuffAttackSpeedMultiplier);

    protected bool CanShoot => AttacksEnabled && Time.time >= nextFireTime;


    protected void Shoot(Vector2 direction)
    {
        if (!CanShoot) return;
        nextFireTime = Time.time + fireRate / Mathf.Max(0.1f, AttackSpeedMultiplier);

        Bullet bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.Setup(AttackDamage);
        bullet.Launch(direction);

        AudioClip clip = ShootClipOverride != null ? ShootClipOverride : defaultShootClip;
        AudioManager.PlaySfx(clip, 0.7f);
    }

    protected Vector2 GetMouseDirection()
    {
        if (Mouse.current == null) return Vector2.right; // por si no hay mouse conectado

        Vector2 screenPos = Mouse.current.position.ReadValue();
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(screenPos);
        mouseWorld.z = 0f;
        return (mouseWorld - firePoint.position).normalized;
    }
}