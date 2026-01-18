using UnityEngine;

[CreateAssetMenu(menuName = "GoldenThread/GenerationProfile")]
public class GenerationProfile : ScriptableObject
{
    public RoomDefinition entrance;
    public RoomDefinition center;
    public RoomDefinition VerticalWell;
}
