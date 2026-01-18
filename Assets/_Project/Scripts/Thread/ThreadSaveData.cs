using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class ThreadSaveData
{
    public List<ThreadNodeData> nodes = new List<ThreadNodeData>();
}

[Serializable]
public class ThreadNodeData
{
    public string roomId;
    public Vector2 position;
    public bool persistent;
}
