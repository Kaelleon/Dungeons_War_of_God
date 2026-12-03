using UnityEngine;

// Conecta el estado del enemigo con su Animator: Speed (float) y Attack (trigger).
[RequireComponent(typeof(EnemyAI), typeof(Rigidbody2D))]
public class EnemyAnimation : MonoBehaviour
{
    [Header("Referencias (se buscan solas si están vacías)")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private EnemyMeleeAttack meleeAttack;
    [SerializeField] private EnemyRangedAttack rangedAttack;

    [Header("Orientación")]
    [SerializeField] private bool spriteFacesRight = true;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    private EnemyAI ai;
    private Rigidbody2D rb;
    private bool hasSpeed, hasAttack;

    private void Awake()
    {
        ai = GetComponent<EnemyAI>();
        rb = GetComponent<Rigidbody2D>();
        if (animator == null) animator = GetComponentInChildren<Animator>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (meleeAttack == null) meleeAttack = GetComponent<EnemyMeleeAttack>();
        if (rangedAttack == null) rangedAttack = GetComponent<EnemyRangedAttack>();

    }

    private void OnEnable()
    {
        if (meleeAttack != null) meleeAttack.OnAttackStarted += HandleAttackStarted;
        if (rangedAttack != null) rangedAttack.OnAttackStarted += HandleAttackStarted;
    }

    private void OnDisable()
    {
        if (meleeAttack != null) meleeAttack.OnAttackStarted -= HandleAttackStarted;
        if (rangedAttack != null) rangedAttack.OnAttackStarted -= HandleAttackStarted;
    }

    private void Start()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;

        foreach (AnimatorControllerParameter p in animator.parameters)
        {
            if (p.nameHash == SpeedHash && p.type == AnimatorControllerParameterType.Float) hasSpeed = true;
            else if (p.nameHash == AttackHash && p.type == AnimatorControllerParameterType.Trigger) hasAttack = true;
        }
    }

    private void Update()
    {
        // Solo "camina" mientras persigue (no durante el aturdimiento ni el ataque)
        if (hasSpeed)
        {
            float speed = ai.currentState == EnemyAI.EnemyState.Chasing ? rb.linearVelocity.magnitude : 0f;
            animator.SetFloat(SpeedHash, speed);
        }

        // Mira hacia el jugador
        if (ai.target != null && spriteRenderer != null)
        {
            float dx = ai.target.position.x - transform.position.x;
            if (Mathf.Abs(dx) > 0.05f) spriteRenderer.flipX = (dx > 0f) != spriteFacesRight;
        }
    }

    private void HandleAttackStarted()
    {
        if (hasAttack) animator.SetTrigger(AttackHash);
    }
}