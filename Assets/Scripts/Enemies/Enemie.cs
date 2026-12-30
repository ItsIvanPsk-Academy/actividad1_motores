using Assets.Scripts;
using UnityEngine;

public class Enemie : MonoBehaviour, IHittable, ICanDie
{
    [SerializeField] private PlayerDiesEvent onPlayerDies;

    public int Life { get; private set; } // Aqui realmente lo suyo sería una abstract o un scriptable object pero para el ejercicio no me daba tiempo
    public int Atk { get; private set; }
    public int Def { get; private set; }
    public int Spd { get; private set; }

    public void Initialize()
    {
        Life = Random.Range(1, EnemieConstants.ENEMIE_MAX_LIFE + 1);
        Atk = Random.Range(1, EnemieConstants.ENEMIE_MAX_ATK + 1);
        Def = Random.Range(0, EnemieConstants.ENEMIE_MAX_DEF + 1);
        Spd = Random.Range(1, EnemieConstants.ENEMIE_MAX_SPD + 1);
    }

    public void Hit(int damage)
    {
        Debug.Log("Hit on player script " +  damage + " pts of dmg");
        if (Life <= 0) return;

        Life -= Mathf.Max(1, damage - Def); // Hacemos un max para que almenos siempre quite 1
        Debug.Log($"{name} recibe un golpe. Vida: {Life}");

        if (Life <= 0)
            Die();
    }

    public void Die()
    {
        // Este metodo es basicamente para añadir aqui efectos de muerte, animaciones etc, para cumplir con el SRP.
        // Para este ejercicio sinceramente no es necesario pero me gusta separarlo todo bien por si las moscas
        Destroy(gameObject);
    }

    private void OnEnable()
    {
        onPlayerDies.OnPlayerDies.AddListener(Die);
    }

    private void OnDisable()
    {
        onPlayerDies.OnPlayerDies.RemoveListener(Die);
    }
}
