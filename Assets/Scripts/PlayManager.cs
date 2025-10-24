using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;


public class PlayManager : MonoBehaviour
{
    public static PlayManager Instance;
    public string playerName;
    public int highScore;
    public string highScoreName;
    private string savePath;
   

    private void Awake()
    {

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            savePath = Application.persistentDataPath + "/savefile.json";
            LoadHighScore();
            
        }
        else
        {
            Destroy(gameObject);
        }
        
    }

    [System.Serializable]
    class SaveData
    {
        public string highScoreName;
        public int highScore;
    }

    public void SaveHighScore()
    {
        SaveData data = new SaveData();
        data.highScoreName = highScoreName;
        data.highScore = highScore;

        string json = JsonUtility.ToJson(data);
        File.WriteAllText(savePath, json);
    }

    public void LoadHighScore()
    {
        if (File.Exists(savePath))
        {
            string json = File.ReadAllText(savePath);
            SaveData data = JsonUtility.FromJson<SaveData>(json);

            highScoreName = data.highScoreName;
            highScore = data.highScore;
        }
    }
    public void DeleteRecord()
    {
        File.Delete(Application.persistentDataPath + "/savefile.json");
    }
   
}
