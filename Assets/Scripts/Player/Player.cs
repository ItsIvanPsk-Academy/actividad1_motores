using UnityEngine;

public class Player: MonoBehaviour, ICanDie
{
    [SerializeField] private Transform InitialPosition;
    [SerializeField] private string Name;
    [SerializeField] private int Life;
    [SerializeField] private int InitialLife;
    [SerializeField] private int Atk;
    [SerializeField] private int Def;
    [SerializeField] private int Speed;
    [SerializeField] private int Armor;

    public void Die()
    {

        Respawn();
        Initialize();
    }

    private void Initialize()
    {
        this.Life = InitialLife;
    }

    private void Respawn()
    {
        gameObject.GetComponent<Transform>().position = InitialPosition.position;
    }

    public void Hit(int damage)
    {
        if (Life <= 0) return;

        Life -= Mathf.Max(1, damage - Def);
        Debug.Log($"{name} recibe un golpe. Vida: {Life}");

        if (Life <= 0)
            Die();
    }
}
