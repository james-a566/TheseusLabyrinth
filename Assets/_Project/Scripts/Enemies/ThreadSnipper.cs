using UnityEngine;

public class ThreadSnipper : MonoBehaviour
{
    [SerializeField] private float snipRadius = 0.75f;
    [SerializeField] private float snipCooldown = 1.0f;

    private float nextSnipTime;

    private void Update()
{
    if (Time.time < nextSnipTime) return;
    if (ThreadManager.I == null) return;

    var rm = FindFirstObjectByType<RoomManager>();
    if (rm == null || rm.CurrentRoom == null) return;

    bool snipped = ThreadManager.I.SeverNearestEdge(
        rm.CurrentRoom.roomId,
        transform.position,
        snipRadius
    );

    if (snipped)
    {
        nextSnipTime = Time.time + snipCooldown;

        // Feedback hooks (optional, but recommended)
        Debug.Log("SNIP!");
        // TODO: play snip SFX
        // TODO: trigger animation / flash
    }
}

}
