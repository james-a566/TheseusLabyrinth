using System;
using UnityEngine;

[Serializable]
public class SaveFile
{
    public int version = 1;
    public LabyrinthData labyrinth;
    public ThreadSaveData thread;
    public PlayerProgressData progress;
}

[Serializable]
public class PlayerProgressData
{
    public int threadCapacity = 10;
    public float baseLightRadius = 1.5f;
    public string[] unlockedAbilities = Array.Empty<string>();

    public string currentRoomId; // optional
}
