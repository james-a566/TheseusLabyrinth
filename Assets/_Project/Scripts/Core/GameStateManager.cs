using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public void OnPlayerDied()
    {
        // Later: clear temporary thread, reset state, etc.
        var rm = FindFirstObjectByType<RoomManager>();
        rm?.LoadEntrance();
    }
}
