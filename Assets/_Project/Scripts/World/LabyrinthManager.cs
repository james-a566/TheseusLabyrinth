using UnityEngine;

public class LabyrinthManager : MonoBehaviour
{
    public static LabyrinthManager I { get; private set; }

    [SerializeField] private GenerationProfile generationProfile;

    public LabyrinthData Data { get; private set; }

    private void Awake()
    {
  
    }

    public void Initialize(SaveManager save)
    {
        if (save.Current.labyrinth == null)
        {
            if (generationProfile == null)
            {
                Debug.LogError("LabyrinthManager is missing GenerationProfile.");
                return;
            }

            Data = LabyrinthGenerator.Generate(generationProfile);
            save.Current.labyrinth = Data;
            save.Save();
        }
        else
        {
            Data = save.Current.labyrinth;
        }
    }
}
