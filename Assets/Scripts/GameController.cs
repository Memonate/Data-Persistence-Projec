using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameController : MonoBehaviour
{
    public static GameController Instance { get; private set; }
    public int HighScore {  get; private set; }
    public string HighScoreName { get; private set; }

    [SerializeField] private TMP_InputField playerNameInput;

    public string PlayerName { get; private set; } = "Player";

    private string savepath;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        
        Instance = this;
        DontDestroyOnLoad(gameObject);

        savepath = Application.persistentDataPath + "/save.json";
        LoadGame();
    }

    public void SavePlayerName()
    {
        if(playerNameInput  != null && !string.IsNullOrWhiteSpace(playerNameInput.text))
        {
            PlayerName = playerNameInput.text.Trim();
            Debug.Log($"Name saved: {PlayerName}");
            SaveGame();
        }
    }

    public void TrySetHighScore(int score)
    {
        if (score > HighScore)
        {
            HighScore = score;
            HighScoreName = PlayerName;

            SaveGame();
        }
    }

    [System.Serializable] public class SaveData
    {
        public string playerName;
        public int HighScore;
        public string HighScoreName;
    }

    public void SaveGame()
    {
        SaveData data = new SaveData();
        data.playerName = PlayerName;
        data.HighScore = HighScore;
        data.HighScoreName = HighScoreName;

        string json = JsonUtility.ToJson(data, true);
        System.IO.File.WriteAllText(savepath, json);
    }

    public void LoadGame()
    {
        if(System.IO.File.Exists(savepath))
        {
            string json = System.IO.File.ReadAllText(savepath);

            SaveData data = JsonUtility.FromJson<SaveData>(json);

            PlayerName = data.playerName;
            HighScore = data.HighScore;
            HighScoreName = data.HighScoreName;
        }
    }

}
