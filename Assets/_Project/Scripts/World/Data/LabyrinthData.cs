using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LabyrinthData
{
    public string seed;
    public string entranceRoomId;
    public string centerRoomId;

    public List<RoomNodeData> rooms = new List<RoomNodeData>();
}

[Serializable]
public class RoomNodeData
{
    public string roomId;
    public string roomDefinitionId;
    public Vector2Int gridPos;
}
