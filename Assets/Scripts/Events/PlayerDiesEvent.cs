using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Player))]
public class PlayerDiesEvent : MonoBehaviour
{
    [SerializeField] private UnityEvent onPlayerDies;

    public UnityEvent OnPlayerDies => onPlayerDies;

    public void PlayerHasDied()
    {
        Debug.Log($"El jugador ha muerto");

        onPlayerDies.Invoke();
    }
}
