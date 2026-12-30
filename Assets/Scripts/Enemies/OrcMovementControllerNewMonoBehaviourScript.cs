using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Enemie))]
public class OrcMovementController : MonoBehaviour, IEnemieMovementController
{
    [SerializeField, Min(0f)] private float stopDistance = 0.8f;
    [SerializeField] private EnemieAttackController enemieAttackController;
    public Vector2 FacingDirection { get; private set; } = Vector2.right;
    private Enemie enemie;
    private Rigidbody2D rb;
    private GameObject player;
    

    private void Awake()
    {
        enemie = GetComponent<Enemie>();
        rb = GetComponent<Rigidbody2D>();

        player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
            Debug.LogWarning($"{name}: no hay ningún objeto con el tag Player.", this);
    }

    private void FixedUpdate() => Move();

    public void Move()
    {
        if (player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 toPlayer = (Vector2)player.transform.position - rb.position;

        FacingDirection = toPlayer.normalized;

        rb.linearVelocity = toPlayer.magnitude > stopDistance
            ? toPlayer.normalized * enemie.Spd
            : Vector2.zero;

        enemieAttackController.CanAttack(toPlayer.magnitude > stopDistance, enemie);
    }
}