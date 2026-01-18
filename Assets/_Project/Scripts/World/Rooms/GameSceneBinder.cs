using UnityEngine;

public class GameSceneBinder : MonoBehaviour
{
    [Header("Scene References")]
    [SerializeField] private Transform roomRoot;
    [SerializeField] private Transform player;



    private void Start()
    {
        var rm = FindFirstObjectByType<RoomManager>();
        if (rm == null)
        {
            Debug.LogError("GameSceneBinder: RoomManager not found.");
            return;
        }

        rm.BindSceneRefs(roomRoot, player);
        rm.LoadEntrance();

        if (FindFirstObjectByType<RoomManager>() == null)
{
    Debug.LogError(
        "GameSceneBinder: RoomManager not found. " +
        "Did you start Play mode from Boot.unity?"
    );
}

    }
    
    
}
