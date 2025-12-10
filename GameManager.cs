using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int score = 0;              
    private int totalScore = 0;        
    private string playerName = "Player";

    public Text scoreText;             

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scoreText == null)
        {
            GameObject textObj = GameObject.FindWithTag("ScoreText");
            if (textObj != null)
                scoreText = textObj.GetComponent<Text>();
        }

        UpdateScoreText();

        if (scene.buildIndex == 0)
            ResetScore();
    }

    public void AddScore(int points)
    {
        score += points;
        totalScore += points;
        UpdateScoreText();
    }

    public void ResetScore()
    {
        score = 0;
        totalScore = 0;
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score;
    }

    public void SetPlayerName(string name)
    {
        playerName = name;
        Debug.Log("Player name set to: " + playerName);
    }

    public string GetPlayerName()
    {
        return playerName;
    }

    public int GetTotalScore()
    {
        return totalScore;
    }
}