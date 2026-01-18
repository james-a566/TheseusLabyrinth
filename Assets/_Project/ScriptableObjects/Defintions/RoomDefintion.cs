using UnityEngine;

[CreateAssetMenu(menuName = "GoldenThread/RoomDefinition")]
public class RoomDefinition : ScriptableObject
{
    public string id;          // "entrance", "vertical_well", etc.
    public GameObject prefab;  // room prefab
}
