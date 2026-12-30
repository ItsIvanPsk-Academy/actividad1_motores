using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class PlayerEnterRoomEvent : MonoBehaviour
{
    [SerializeField] private bool triggerOnce = true;
    [SerializeField] private UnityEvent onPlayerEnteredRoom;

    private bool hasTriggered;
    private void Awake() => Debug.Log($"Trigger activo: {name}", this);
    public UnityEvent OnPlayerEnteredRoom => onPlayerEnteredRoom;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log($"Ha entrado {collision.name}, tag: {collision.tag}");
        if (triggerOnce && hasTriggered) return;
        if (!collision.CompareTag("Player")) return;

        hasTriggered = true;
        onPlayerEnteredRoom.Invoke();
    }
}
