using UnityEngine;

public static class LabyrinthGenerator
{
    public static LabyrinthData Generate(GenerationProfile profile)
    {
        // Tiny stub: Entrance + Center
        var data = new LabyrinthData
        {
            seed = System.Guid.NewGuid().ToString("N"),
            entranceRoomId = profile.entrance.id,
            centerRoomId = profile.center.id
        };

        data.rooms.Add(new RoomNodeData { roomId = "entrance_000", roomDefinitionId = profile.entrance.id, gridPos = Vector2Int.zero });
        data.rooms.Add(new RoomNodeData { roomId = "center_999", roomDefinitionId = profile.center.id, gridPos = new Vector2Int(10, 0) });

        return data;
    }
}
