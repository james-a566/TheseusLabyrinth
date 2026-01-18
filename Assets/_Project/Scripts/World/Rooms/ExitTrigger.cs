using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class ExitTrigger : MonoBehaviour
{
    [SerializeField] private RoomExit exit;

    private void Reset()
    {
        var col = GetComponent<Collider2D>();
        col.isTrigger = true;
        exit = GetComponent<RoomExit>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (exit == null)
        {
            Debug.LogError("ExitTrigger: Missing RoomExit reference.");
            return;
        }

        var rm = FindFirstObjectByType<RoomManager>();
if (rm == null) return;
if (rm.TransitionLocked) return;

rm.RequestTransition(exit);

    }
}
