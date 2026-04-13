using System.IO;
using UnityEngine;

public class SaveLoadManager : MonoBehaviour
{
    private static SaveLoadManager _instance;
    public static SaveLoadManager Instance
    {
        get
        {
            if (_instance == null)
            {
                GameObject go = new GameObject("SaveLoadManager");
                _instance = go.AddComponent<SaveLoadManager>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    private string SaveFilePath => Path.Combine(Application.persistentDataPath, "geomemory_data.json");

    private SavedContentCollection contentCollection;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        DontDestroyOnLoad(gameObject);
        LoadData();
    }

    public void SaveContent(ContentData content)
    {
        if (contentCollection == null)
            contentCollection = new SavedContentCollection();

        contentCollection.contents.Add(content);
        SaveData();
        Debug.Log($"Content saved: {content.id} at ({content.latitude}, {content.longitude})");
    }

    public SavedContentCollection GetAllContent()
    {
        return contentCollection ?? new SavedContentCollection();
    }

    private void SaveData()
    {
        try
        {
            string json = JsonUtility.ToJson(contentCollection, true);
            File.WriteAllText(SaveFilePath, json);
            Debug.Log($"Data saved to: {SaveFilePath}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to save data: {e.Message}");
        }
    }

    private void LoadData()
    {
        try
        {
            if (File.Exists(SaveFilePath))
            {
                string json = File.ReadAllText(SaveFilePath);
                contentCollection = JsonUtility.FromJson<SavedContentCollection>(json);
                Debug.Log($"Loaded {contentCollection.contents.Count} content items");
            }
            else
            {
                contentCollection = new SavedContentCollection();
                Debug.Log("No save file found, created new collection");
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Failed to load data: {e.Message}");
            contentCollection = new SavedContentCollection();
        }
    }
}
