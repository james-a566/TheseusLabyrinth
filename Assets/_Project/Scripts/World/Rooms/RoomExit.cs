using UnityEngine;

public enum ExitDirection { Left, Right, Up, Down }

public class RoomExit : MonoBehaviour
{
    public ExitDirection direction;

    // Optional: lets you have multiple exits in one direction later
    public string exitId = "";
}
