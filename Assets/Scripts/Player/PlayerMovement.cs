using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;

    private Rigidbody2D rb;
    private InputAction moveAction;
    private Vector2 moveInput;
    public bool CanMove { get; set; } = true;
    public float SpeedMultiplier => Mathf.Max(0.1f, BaseSpeedMultiplier + BuffSpeedBonus);
    public Vector2 MoveInput => moveInput;
    public Vector2 LastDirection { get; private set; } = Vector2.right;
    public float BaseSpeedMultiplier { get; set; } = 1f;  // personaje + objetos
    public float BuffSpeedBonus { get; set; } = 0f;       // habilidades temporales

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Acción creada por código: no necesitas un archivo de Input Actions
        moveAction = new InputAction("Move", InputActionType.Value);
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/w")
            .With("Down", "<Keyboard>/s")
            .With("Left", "<Keyboard>/a")
            .With("Right", "<Keyboard>/d");
        moveAction.AddCompositeBinding("2DVector")
            .With("Up", "<Keyboard>/upArrow")
            .With("Down", "<Keyboard>/downArrow")
            .With("Left", "<Keyboard>/leftArrow")
            .With("Right", "<Keyboard>/rightArrow");
        moveAction.AddBinding("<Gamepad>/leftStick");
    }

    private void OnEnable() => moveAction.Enable();
    private void OnDisable() => moveAction.Disable();

    private void Update()
    {
        Vector2 raw = moveAction.ReadValue<Vector2>();
        moveInput = Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f);//evita que la diagonal sea mas rapida
        if (moveInput.sqrMagnitude > 0.01f) LastDirection = moveInput.normalized;
    }

    private void FixedUpdate()
    {
        if (!CanMove) return;
        rb.linearVelocity = moveInput * (moveSpeed * SpeedMultiplier);
    }
}