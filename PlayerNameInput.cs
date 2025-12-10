using UnityEngine;
using TMPro;

public class PlayerNameInput : MonoBehaviour
{
    public TMP_InputField inputField;

    private void Start()
    {
        if (inputField == null)
            inputField = GetComponent<TMP_InputField>();

        if (GameManager.Instance != null)
            inputField.text = GameManager.Instance.GetPlayerName();

        Debug.Log("PlayerNameInput Start: InputField text = " + inputField.text);
    }

    public void OnNameEdited(string newName)
    {
        Debug.Log("OnNameEdited called with: " + newName);
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SetPlayerName(newName);
        }
    }
}