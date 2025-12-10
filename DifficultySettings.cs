using UnityEngine;
using TMPro;

public class DifficultySettings : MonoBehaviour
{
    public TMP_Dropdown dropdown;
    public static int difficulty = 0;

    public float balloonBaseSpeed = 0.5f;
    public float beeBaseSpeed = 1f;

    public float[] difficultyMultiplier = { 0.75f, 1f, 1.5f }; 

    public static float balloonSpeed;
    public static float beeSpeed;

    private void Start()
    {
        if (dropdown != null)
        {
            dropdown.value = difficulty; 
            dropdown.onValueChanged.AddListener(SetDifficulty); 
        }

        UpdateSpeeds();
    }

    public void SetDifficulty(int value)
    {
        difficulty = value;
        UpdateSpeeds();
        Debug.Log("Difficulty set to: " + difficulty);
    }

    public void UpdateSpeeds()
    {
        balloonSpeed = balloonBaseSpeed * difficultyMultiplier[difficulty];
        beeSpeed = beeBaseSpeed * difficultyMultiplier[difficulty];

        Debug.Log($"Balloon speed: {balloonSpeed}, Bee speed: {beeSpeed}");
    }
}