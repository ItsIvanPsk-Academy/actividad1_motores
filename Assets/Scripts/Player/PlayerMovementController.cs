using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovementController : MonoBehaviour, IPlayerMovementController
{
    private const float InputThreshold = 0.01f;

    private static readonly int IsMovingHash = Animator.StringToHash("IsMoving");

    [Header("Movement")]
    [SerializeField] private float speed = 4f;

    [Header("Render")]
    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Animator animator;

    private Rigidbody2D rb;
    private InputAction moveAction;

    public Vector2 MoveInput { get; private set; } // No tengo claro que en Unity usar propperties sea correcto, pero trabajo de dev de .Net y me vienen aqui bien :)
    public Vector2 FacingDirection { get; private set; } = Vector2.right;
    public bool IsMoving => MoveInput.sqrMagnitude > InputThreshold;
    public bool CanMove { get; private set; } = true;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;

        moveAction = InputSystem.actions.FindAction("Player/Move", throwIfNotFound: true); // Aqui cojo la direccion en memoria de la accion para recuperar su valor, y lanzo una excepcion en caso de que no 
    }

    private void Update()
    {
        MoveInput = CanMove
            ? Vector2.ClampMagnitude(moveAction.ReadValue<Vector2>(), 1f)
            : Vector2.zero;

        if (!CanMove) return;

        rb.linearVelocity = MoveInput * speed;

        if (IsMoving)
            FacingDirection = MoveInput.normalized;

        if (spriteRenderer != null && Mathf.Abs(MoveInput.x) > InputThreshold)
            spriteRenderer.flipX = MoveInput.x < 0f;

        if (animator == null) return;

        animator.SetBool(IsMovingHash, IsMoving);
    }

    public void SetMovementEnabled(bool isEnabled)
    {
        CanMove = isEnabled;

        if (isEnabled) return;

        MoveInput = Vector2.zero;
        rb.linearVelocity = Vector2.zero;
    }
}