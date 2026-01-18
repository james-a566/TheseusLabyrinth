using UnityEngine;

public class RoomInstance : MonoBehaviour
{
    [Header("Runtime identity")]
    public string roomId;
    public string roomDefinitionId;

    [Header("Spawn Anchors")]
    public Transform defaultSpawn;
    public Transform spawnLeft;
    public Transform spawnRight;
    public Transform spawnUp;
    public Transform spawnDown;

    public Transform GetSpawnForEntry(ExitDirection enteredFrom)
    {
        // If we entered from LEFT, that means we came through the LEFT doorway,
        // so we should appear at Spawn_Left. (We’ll define enteredFrom accordingly.)
        return enteredFrom switch
        {
            ExitDirection.Left  => spawnLeft  != null ? spawnLeft  : defaultSpawn,
            ExitDirection.Right => spawnRight != null ? spawnRight : defaultSpawn,
            ExitDirection.Up    => spawnUp    != null ? spawnUp    : defaultSpawn,
            ExitDirection.Down  => spawnDown  != null ? spawnDown  : defaultSpawn,
            _ => defaultSpawn
        };
    }
}
