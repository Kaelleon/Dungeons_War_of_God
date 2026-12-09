using System.Collections;
using System;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(PlayerMovement), typeof(PlayerHealth))]
public class PlayerDash : MonoBehaviour
{
    [Header("Configuración Base")]
    public float dashBaseSpeed = 15f;
    public float dashDuration = 0.2f;
    public float dashBaseCooldown = 2f;

    [Header("Colisiones")]
    [SerializeField] private LayerMask enemyLayers;               
    [SerializeField] private float collisionGraceAfterDash = 0.15f;

    [Header("VFX")]
    [SerializeField] private GameObject dashVfxPrefab;
    [SerializeField] private float vfxDuration = 0.3f;
    [SerializeField] private bool rotateVfx = true;

    public float EvasionMultiplier { get; set; } = 1f; // Se conectará desde el GameFlowManager

    private Rigidbody2D rb;
    private PlayerMovement movement;
    private PlayerHealth health;

    private bool isDashing = false;
    private float lastDashTime = -10f;

    public event Action OnDashStarted;
    public float Cooldown => dashBaseCooldown / Mathf.Max(0.1f, EvasionMultiplier);
    public float CooldownRemaining => Mathf.Max(0f, lastDashTime + Cooldown - Time.time);

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movement = GetComponent<PlayerMovement>();
        health = GetComponent<PlayerHealth>();
    }

    private void Update()
    {
        if (!movement.CanMove) return;

        if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            float currentCooldown = dashBaseCooldown / Mathf.Max(0.1f, EvasionMultiplier);

            if (!isDashing && Time.time >= lastDashTime + Cooldown) StartCoroutine(DashRoutine());
        }
    }

    private IEnumerator DashRoutine()
    {
        isDashing = true;
        lastDashTime = Time.time;

        movement.CanMove = false;
        health.PushInvulnerability();
        SetEnemyCollisionIgnored(true); // atraviesa a los enemigos
        OnDashStarted?.Invoke();

        Vector2 dashDir = movement.MoveInput.sqrMagnitude > 0.01f
            ? movement.MoveInput.normalized
            : movement.LastDirection;

        SpawnDashVfx(dashDir);

        rb.linearVelocity = dashDir * (dashBaseSpeed * EvasionMultiplier);

        yield return new WaitForSeconds(dashDuration);

        health.PopInvulnerability();
        movement.CanMove = !health.IsDead; // si murió durante el dash, no recupera el control
        isDashing = false;

        // Un instante más sin chocar, por si el dash termina dentro de un grupo de enemigos
        yield return new WaitForSeconds(collisionGraceAfterDash);
        SetEnemyCollisionIgnored(false);
    }

    private void SetEnemyCollisionIgnored(bool ignored)
    {
        for (int layer = 0; layer < 32; layer++)
            if ((enemyLayers.value & (1 << layer)) != 0)
                Physics2D.IgnoreLayerCollision(gameObject.layer, layer, ignored);
    }

    private void SpawnDashVfx(Vector2 dashDir)
    {
        if (dashVfxPrefab == null) return;

        Quaternion rotation = rotateVfx
            ? Quaternion.Euler(0f, 0f, Mathf.Atan2(dashDir.y, dashDir.x) * Mathf.Rad2Deg)
            : Quaternion.identity;

        GameObject vfx = Instantiate(dashVfxPrefab, transform.position, rotation);

        SpriteRenderer sr = vfx.GetComponentInChildren<SpriteRenderer>();
        if (sr != null && dashDir.x < 0f)
        {
            if (rotateVfx) sr.flipY = true;
            else sr.flipX = true;
        }

        Destroy(vfx, vfxDuration);
    }

    private void OnDisable() => SetEnemyCollisionIgnored(false);
}
