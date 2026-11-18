using UnityEngine;

// Conecta movimiento y ataque del jugador con el Animator del personaje.
// El controller debe tener: Speed (float), Attack (trigger) y, opcional, AttackSpeed (float).
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimation : MonoBehaviour
{
    [Header("Referencias (se buscan solas si están vacías)")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private MeleeAttack meleeAttack;

    [Header("Orientación")]
    [SerializeField] private bool spriteFacesRight = true;    // hacia dónde mira el dibujo original
    [SerializeField] private float flipDeadZone = 0.1f;       // velocidad mínima en X para girar
    [SerializeField] private float attackFacingLock = 0.35f;  // tras atacar, caminar no gira al personaje

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");
    private static readonly int AttackSpeedHash = Animator.StringToHash("AttackSpeed");

    private Rigidbody2D rb;
    private bool hasSpeed, hasAttack, hasAttackSpeed;
    private float facingLockUntil;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponent<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponent<SpriteRenderer>();
        if (meleeAttack == null) meleeAttack = GetComponent<MeleeAttack>();
    }

    private void OnEnable()
    {
        if (meleeAttack != null) meleeAttack.OnAttackStarted += HandleAttackStarted;
    }

    private void OnDisable()
    {
        if (meleeAttack != null) meleeAttack.OnAttackStarted -= HandleAttackStarted;
    }

    private void Start() => Refresh();

    // PlayerVisuals lo llama cada vez que cambia el controller (al elegir personaje)
    public void Refresh()
    {
        hasSpeed = hasAttack = hasAttackSpeed = false;
        if (animator == null || !animator.enabled || animator.runtimeAnimatorController == null) return;

        // Solo se usan los parámetros que el controller realmente tiene (evita advertencias)
        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.nameHash == SpeedHash && p.type == AnimatorControllerParameterType.Float) hasSpeed = true;
            else if (p.nameHash == AttackHash && p.type == AnimatorControllerParameterType.Trigger) hasAttack = true;
            else if (p.nameHash == AttackSpeedHash && p.type == AnimatorControllerParameterType.Float) hasAttackSpeed = true;
        }
    }

    private void Update()
    {
        // Mira hacia donde camina, salvo justo después de atacar
        float vx = rb.linearVelocity.x;
        if (Time.time >= facingLockUntil && Mathf.Abs(vx) > flipDeadZone) SetFacing(vx > 0f);

        if (hasSpeed) animator.SetFloat(SpeedHash, rb.linearVelocity.magnitude);
        if (hasAttackSpeed && meleeAttack != null)
            animator.SetFloat(AttackSpeedHash, meleeAttack.AttackSpeedMultiplier);
    }

    private void HandleAttackStarted(Vector2 direction)
    {
        // Gira hacia donde apunta el mouse
        if (Mathf.Abs(direction.x) > 0.05f) SetFacing(direction.x > 0f);
        facingLockUntil = Time.time + attackFacingLock;

        if (hasAttack) animator.SetTrigger(AttackHash);
    }

    private void SetFacing(bool faceRight)
    {
        if (spriteRenderer != null) spriteRenderer.flipX = faceRight != spriteFacesRight;
    }
}