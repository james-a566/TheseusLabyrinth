using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    public static SaveManager I { get; private set; }

    private const string FileName = "save_01.json";
    public SaveFile Current { get; private set; }

    private string PathToFile => System.IO.Path.Combine(Application.persistentDataPath, FileName);

    private void Awake()
    {
       
    }

    public void Initialize()
    {
        LoadOrCreate();
        Debug.Log($"Save path: {Application.persistentDataPath}");

    }

    public void LoadOrCreate()
    {
        if (File.Exists(PathToFile))
        {
            var json = File.ReadAllText(PathToFile);
            Current = JsonUtility.FromJson<SaveFile>(json);
        }
        else
        {
            Current = new SaveFile
            {
                labyrinth = null,
                thread = new ThreadSaveData(),
                progress = new PlayerProgressData()
            };
            Save();
        }
    }

    public void Save()
    {
        var json = JsonUtility.ToJson(Current, true);
        File.WriteAllText(PathToFile, json);
    }
}
