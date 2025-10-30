using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LevelManager : MonoBehaviour
{
    private static LevelManager instance;
    public static LevelManager Instance => instance;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("LevelManager initialized.");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void EnsureExists()
    {
        if (instance == null)
        {
            GameObject go = new GameObject("LevelManager");
            instance = go.AddComponent<LevelManager>();
            Debug.Log("LevelManager created dynamically.");
        }
    }

    public void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentIndex + 1;
        if (nextIndex >= SceneManager.sceneCountInBuildSettings)
            nextIndex = 0;

        Debug.Log($"Loading next level: {nextIndex}");
        SceneManager.LoadScene(nextIndex);
    }

    public void RestartLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        Debug.Log($"Restarting level: {currentIndex}");
        SceneManager.LoadScene(currentIndex);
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
}