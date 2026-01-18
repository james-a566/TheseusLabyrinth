using UnityEngine;

[CreateAssetMenu(menuName = "GoldenThread/RoomDatabase")]
public class RoomDatabase : ScriptableObject
{
    public RoomDefinition[] rooms;

    public RoomDefinition Get(string id)
    {
        foreach (var r in rooms)
        {
            if (r != null && r.id == id)
                return r;
        }

        Debug.LogError($"RoomDatabase: Missing RoomDefinition with id '{id}'");
        return null;
    }
}
