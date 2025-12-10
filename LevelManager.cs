using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;
    public static LevelManager Instance => instance;

    [Header("Bird Reference")]
    public PlayerMovement bird;

    private List<BalloonMovement> activeBalloons = new List<BalloonMovement>();

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("LevelManager initialized.");

            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        bird = FindFirstObjectByType<PlayerMovement>();
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    public static void EnsureExists()
    {
        if (instance == null)
        {
            GameObject go = new GameObject("LevelManager");
            instance = go.AddComponent<LevelManager>();
            Debug.Log("LevelManager created dynamically.");
        }

        if (instance.bird == null)
            instance.bird = FindFirstObjectByType<PlayerMovement>();
    }

    public void RegisterBalloon(BalloonMovement balloon)
    {
        if (!activeBalloons.Contains(balloon))
            activeBalloons.Add(balloon);
    }

    public void BalloonPopped(BalloonMovement balloon)
    {
        if (activeBalloons.Contains(balloon))
            activeBalloons.Remove(balloon);
    }

    public void LoadNextLevel()
    {
        AddHighScore();
        TriggerBirdCelebrate();

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            nextIndex = 0;

        SceneManager.LoadScene(nextIndex);
    }

    public void RestartLevel()
    {
        AddHighScore();

        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex);
    }

    private void AddHighScore()
    {
        if (GameManager.Instance != null && HighScoresManager.Instance != null)
        {
            HighScoresManager.Instance.AddScore(
                GameManager.Instance.GetPlayerName(),
                GameManager.Instance.score
            );
        }
    }

    public void LoadNextLevelDelayed(float delay)
    {
        StartCoroutine(LoadNextLevelCoroutine(delay));
    }

    public void RestartLevelDelayed(float delay)
    {
        StartCoroutine(RestartLevelCoroutine(delay));
    }

    private IEnumerator LoadNextLevelCoroutine(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);
        LoadNextLevel();
    }

    private IEnumerator RestartLevelCoroutine(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);
        RestartLevel();
    }

    private void TriggerBirdCelebrate()
    {
        if (bird != null)
            bird.Celebrate();
    }
}