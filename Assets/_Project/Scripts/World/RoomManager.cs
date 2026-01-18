
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    
    public bool TransitionLocked { get; private set; }
private float transitionUnlockTime;

private void Update()
{
    if (TransitionLocked && Time.time >= transitionUnlockTime)
        TransitionLocked = false;
}

private void LockTransitions(float seconds)
{
    TransitionLocked = true;
    transitionUnlockTime = Time.time + seconds;
}


    private static ExitDirection Opposite(ExitDirection d) => d switch
    {
        ExitDirection.Left => ExitDirection.Right,
        ExitDirection.Right => ExitDirection.Left,
        ExitDirection.Up => ExitDirection.Down,
        ExitDirection.Down => ExitDirection.Up,
        _ => d
    };


    // TEMP hardcoded transition map (D1)
    private readonly Dictionary<(string fromDef, ExitDirection dir), string> transitions
        = new Dictionary<(string, ExitDirection), string>
    {
    { ("entrance", ExitDirection.Right), "vertical" },
    { ("vertical", ExitDirection.Left), "entrance" },
    };

public void RequestTransition(RoomExit exit)
{
    if (currentRoom == null)
    {
        Debug.LogError("RoomManager: No current room.");
        return;
    }

    string fromDef = currentRoom.roomDefinitionId;
    if (string.IsNullOrWhiteSpace(fromDef))
    {
        Debug.LogError("RoomManager: currentRoom.roomDefinitionId is empty.");
        return;
    }

    if (!transitions.TryGetValue((fromDef, exit.direction), out var nextDef))
    {
        Debug.LogWarning($"RoomManager: No transition from {fromDef} via {exit.direction}");
        return;
    }

    var entryFrom = Opposite(exit.direction); // exiting right -> entering from left
    LoadRoomByDefinition(nextDef, $"{nextDef}_000", entryFrom);


}



    public static RoomManager I { get; private set; }

    [Header("Scene refs (in Game scene)")]
    [SerializeField] private Transform roomRoot;   // empty parent in Game scene
    [SerializeField] private Transform player;     // your player transform in Game scene

    [Header("Database (in Systems prefab)")]
    [SerializeField] private RoomDatabase roomDatabase;

    private RoomInstance currentRoom;
    public RoomInstance CurrentRoom => currentRoom;


    private void Awake()
    {

    }

    // Called from Game scene (or bootstrapper) once scene is loaded and refs exist
    public void BindSceneRefs(Transform roomRootRef, Transform playerRef)
    {
        roomRoot = roomRootRef;
        player = playerRef;
    }

    public void LoadEntrance()
{
    var lab = FindFirstObjectByType<LabyrinthManager>();
    if (lab == null || lab.Data == null)
    {
        Debug.LogError("RoomManager: Labyrinth not ready.");
        return;
    }

    string entranceDefId = lab.Data.entranceRoomId;

    if (string.IsNullOrWhiteSpace(entranceDefId))
    {
        Debug.LogWarning("RoomManager: Labyrinth entranceRoomId was empty. Falling back to 'entrance'.");
        entranceDefId = "entrance";
    }

    LoadRoomByDefinition(entranceDefId, "entrance_000");
}


    public void LoadRoomByDefinition(string roomDefinitionId, string roomId, ExitDirection entryFrom = ExitDirection.Left)
    {
    if (roomDatabase == null)
    {
        Debug.LogError("RoomManager: RoomDatabase not assigned.");
        return;
    }
    if (roomRoot == null || player == null)
    {
        Debug.LogError("RoomManager: Scene refs not bound (roomRoot/player).");
        return;
    }

    var def = roomDatabase.Get(roomDefinitionId);
    if (def == null || def.prefab == null)
    {
        Debug.LogError($"RoomManager: Missing RoomDefinition/prefab for id={roomDefinitionId}");
        return; // IMPORTANT: don't destroy current room
    }

    // Instantiate new room first
    var go = Instantiate(def.prefab, roomRoot);
    var newRoom = go.GetComponent<RoomInstance>() ?? go.AddComponent<RoomInstance>();
    newRoom.roomId = roomId;
    newRoom.roomDefinitionId = roomDefinitionId;

    // Now destroy old room
    if (currentRoom != null)
        Destroy(currentRoom.gameObject);

    currentRoom = newRoom;

    // Place player
    // After instantiating and setting currentRoom...
var spawn = currentRoom.GetSpawnForEntry(entryFrom);
if (spawn != null)
    player.position = spawn.position;
    var cam = Camera.main;
if (cam != null)
{
    var follow = cam.GetComponent<CameraFollow2D>();
    follow?.SnapToTarget();
}

else if (currentRoom.defaultSpawn != null)
            player.position = currentRoom.defaultSpawn.position;

    LockTransitions(0.25f);

    var tm = FindFirstObjectByType<ThreadManager>();
    tm?.SpawnForRoom(roomId);
}

}
