using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemieAttackController : MonoBehaviour
{

    [SerializeField, Min(0f)] private float attackDistance = 0.8f;
    [SerializeField, Min(0f)] private float attackRadius = 0.6f;
    [SerializeField, Min(0f)] private float cooldown = 0.4f;
    [Tooltip("Opcional: vacío = ataca sin animación.")]
    [SerializeField] private Animator animator;

    private OrcMovementController movement;
    private float nextAttackTime = 1f;


    private Vector2 AttackCenter =>
        (Vector2)transform.position + (movement?.FacingDirection ?? Vector2.right) * attackDistance;

    public void CanAttack(bool canAttack, Enemie enemie)
    {
        if (!canAttack) return;

        Attack(enemie.Atk);
    }

    private void Attack(int dmg) 
    {
        nextAttackTime = Time.time + cooldown;

        foreach (Collider2D hit in Physics2D.OverlapCircleAll(AttackCenter, attackRadius))
        {
            if (!hit.gameObject.CompareTag(PlayerConstants.PLAYER_TAG))
                continue;
            Debug.Log("hit " + hit.gameObject.name);
            if (hit.TryGetComponent(out Player player))
            {
                player.Hit(dmg);
            }
        }
    }
}
