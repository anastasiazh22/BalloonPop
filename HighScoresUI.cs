using UnityEngine;
using TMPro;

public class HighScoresUI : MonoBehaviour
{
    public TMP_Text highScoresText;

    public void ShowHighScores()
    {
        gameObject.SetActive(true);
        UpdateHighScoresText();
    }

    public void HideHighScores()
    {
        gameObject.SetActive(false);
    }

    private void UpdateHighScoresText()
    {
        if (highScoresText == null) return;

        highScoresText.text = "High Scores\n\n";
        var scores = HighScoresManager.Instance.GetHighScores();
        for (int i = 0; i < scores.Count; i++)
        {
            highScoresText.text += $"{i + 1}. {scores[i].playerName} - {scores[i].score}\n";
        }
    }
}