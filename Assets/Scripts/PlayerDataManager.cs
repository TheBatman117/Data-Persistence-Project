using System;
using System.IO;
using UnityEngine;

public class PlayerDataManager : MonoBehaviour
{
    public static PlayerDataManager Instance { get; private set; }

    public string PlayerName { get; private set; } = "Player";
    public string BestPlayerName { get; private set; } = "None";
    public int BestScore { get; private set; } = 0;

    [Serializable]
    private class SaveData
    {
        public string bestPlayerName;
        public int bestScore;
    }

    private string SavePath => Path.Combine(Application.persistentDataPath, "breakout_highscore.json");

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadHighScore();
    }

    public void SetPlayerName(string playerName)
    {
        PlayerName = string.IsNullOrWhiteSpace(playerName)
            ? "Player"
            : playerName.Trim();
    }

    public void CheckForNewHighScore(int currentScore)
    {
        if (currentScore <= BestScore)
            return;

        BestScore = currentScore;
        BestPlayerName = PlayerName;
        SaveHighScore();
    }

    private void SaveHighScore()
    {
        SaveData data = new SaveData
        {
            bestPlayerName = BestPlayerName,
            bestScore = BestScore
        };

        try
        {
            File.WriteAllText(SavePath, JsonUtility.ToJson(data, true));
        }
        catch (Exception ex)
        {
            Debug.LogError("Could not save Breakout high score: " + ex.Message);
        }
    }

    private void LoadHighScore()
    {
        if (!File.Exists(SavePath))
            return;

        try
        {
            SaveData data = JsonUtility.FromJson<SaveData>(File.ReadAllText(SavePath));
            if (data == null)
                return;

            BestScore = Mathf.Max(0, data.bestScore);
            BestPlayerName = string.IsNullOrWhiteSpace(data.bestPlayerName)
                ? "None"
                : data.bestPlayerName;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("Could not load Breakout high score: " + ex.Message);
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
