using UnityEngine;
using TMPro;

public class PlayerNameDisplayTMP : MonoBehaviour
{
    private TMP_Text uiText;

    void Start()
    {
        uiText = GetComponent<TMP_Text>();
        UpdateName();
    }

    void Update()
    {
        UpdateName();
    }

    void UpdateName()
    {
        if (GameManager.Instance != null)
            uiText.text = "Player: " + GameManager.Instance.GetPlayerName();
    }
}