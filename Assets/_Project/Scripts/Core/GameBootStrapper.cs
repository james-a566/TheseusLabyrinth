using UnityEngine;
using UnityEngine.SceneManagement;

public class GameBootstrapper : MonoBehaviour
{
    [Header("Scene Flow")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("Systems Prefab (optional)")]
    [SerializeField] private GameObject systemsPrefab;

    private void Awake()
    {
        // Ensure exactly one Systems instance exists.
        if (FindFirstObjectByType<SaveManager>() == null)
        {
            if (systemsPrefab != null)
            {
                Instantiate(systemsPrefab);
            }
            else
            {
                Debug.LogWarning("No Systems prefab assigned to GameBootstrapper. Make sure Systems exists in Boot scene.");
            }
        }

        // Initialize save + labyrinth (they should be present now).
        var save = FindFirstObjectByType<SaveManager>();
        if (save == null)
        {
            Debug.LogError("SaveManager not found. Systems prefab missing SaveManager?");
            return;
        }
        save.Initialize();

        var labyrinth = FindFirstObjectByType<LabyrinthManager>();
        if (labyrinth == null)
        {
            Debug.LogError("LabyrinthManager not found. Systems prefab missing LabyrinthManager?");
            return;
        }
        labyrinth.Initialize(save);

        // Load the main game scene
        SceneManager.LoadScene(gameSceneName);
    }
}
