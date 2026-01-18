using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerThreadPlacer : MonoBehaviour
{
    [SerializeField] private float placeCooldown = 0.15f;
    [SerializeField] private Vector2 placeOffset = new Vector2(0f, -0.6f);
    [SerializeField] private float gridSize = 0.5f;

    private float nextPlaceTime;

    public void OnPlaceThread(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;
        if (Time.time < nextPlaceTime) return;
        nextPlaceTime = Time.time + placeCooldown;

        var rm = FindFirstObjectByType<RoomManager>();
        if (rm == null || rm.CurrentRoom == null)
            return;

        if (ThreadManager.I == null)
            return;

        Vector3 pos = transform.position + (Vector3)placeOffset;

        if (gridSize > 0.001f)
        {
            pos.x = Mathf.Round(pos.x / gridSize) * gridSize;
            pos.y = Mathf.Round(pos.y / gridSize) * gridSize;
        }

        bool ok = ThreadManager.I.TryPlaceOrExtend(rm.CurrentRoom.roomId, pos);
        if (!ok)
            Debug.Log("Thread: can't place (too far from anchor or not enough spool).");
    }

    public void OnReclaimThread(InputAction.CallbackContext ctx)
    {
        if (!ctx.performed) return;

        var rm = FindFirstObjectByType<RoomManager>();
        if (rm == null || rm.CurrentRoom == null)
            return;

        ThreadManager.I?.TryReclaimLast(rm.CurrentRoom.roomId);
    }
}
