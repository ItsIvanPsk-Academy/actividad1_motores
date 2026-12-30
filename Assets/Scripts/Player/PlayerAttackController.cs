using Assets.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(PlayerMovementController))]
public class PlayerAttackController : MonoBehaviour, IAttack
{
    private static readonly int AttackHash = Animator.StringToHash("Attack");

    [SerializeField, Min(1)] private int damage = 5;
    [SerializeField, Min(0f)] private float attackDistance = 0.8f;
    [SerializeField, Min(0f)] private float attackRadius = 0.6f;
    [SerializeField, Min(0f)] private float cooldown = 0.4f;
    [Tooltip("Opcional: vacío = ataca sin animación.")]
    [SerializeField] private Animator animator;

    private PlayerMovementController movement;
    private InputAction attackAction;
    private float nextAttackTime;

    private Vector2 AttackCenter =>
        (Vector2)transform.position + (movement?.FacingDirection ?? Vector2.right) * attackDistance;

    private void Awake()
    {
        movement = GetComponent<PlayerMovementController>();
        attackAction = InputSystem.actions.FindAction("Attack", throwIfNotFound: true);
    }

    private void Update()
    {
        if (attackAction.WasPressedThisFrame() && Time.time >= nextAttackTime)
        {
            Debug.Log(attackAction.WasPressedThisFrame());
            Attack();
        }
    }

    public void Attack()
    {
        nextAttackTime = Time.time + cooldown;

        if (animator != null)
            animator.SetTrigger(AttackHash);

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(AttackCenter, attackRadius))
        {
            if (!hit.gameObject.CompareTag(EnemieConstants.ENEMIE_TAG))
                continue;
            Debug.Log("hit" + hit.gameObject.name);
            if (hit.TryGetComponent(out IHittable hittable))
            {
                hittable.Hit(damage);
            }
        }
    }
}