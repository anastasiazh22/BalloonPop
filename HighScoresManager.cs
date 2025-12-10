using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ScoreEntry
{
    public string playerName;
    public int score;
}

public class HighScoresManager : MonoBehaviour
{
    public static HighScoresManager Instance;
    public List<ScoreEntry> highScores = new List<ScoreEntry>();
    public int maxScores = 5;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadHighScores();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddScore(string playerName, int score)
    {
        highScores.Add(new ScoreEntry { playerName = playerName, score = score });
        highScores.Sort((a, b) => b.score.CompareTo(a.score)); 
        if (highScores.Count > maxScores)
            highScores.RemoveAt(highScores.Count - 1);

        SaveHighScores();
    }

    public List<ScoreEntry> GetHighScores()
    {
        return highScores;
    }

    public void SaveHighScores()
    {
        for (int i = 0; i < highScores.Count; i++)
        {
            PlayerPrefs.SetString($"HS_Name_{i}", highScores[i].playerName);
            PlayerPrefs.SetInt($"HS_Score_{i}", highScores[i].score);
        }
        PlayerPrefs.SetInt("HS_Count", highScores.Count);
        PlayerPrefs.Save();
    }

    public void LoadHighScores()
    {
        highScores.Clear();
        int count = PlayerPrefs.GetInt("HS_Count", 0);
        for (int i = 0; i < count; i++)
        {
            string name = PlayerPrefs.GetString($"HS_Name_{i}", "Player");
            int score = PlayerPrefs.GetInt($"HS_Score_{i}", 0);
            highScores.Add(new ScoreEntry { playerName = name, score = score });
        }
    }
}