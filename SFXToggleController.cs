using UnityEngine;
using UnityEngine.UI;

public class SFXToggleController : MonoBehaviour
{
    public Toggle sfxToggle;
    private float previousVolume = 1f;

    void Start()
    {
        if (sfxToggle != null)
        {
            sfxToggle.isOn = AudioListener.volume > 0;
            sfxToggle.onValueChanged.AddListener(OnToggleChanged);
        }
    }

    private void OnToggleChanged(bool isOn)
    {
        if (isOn)
        {
            AudioListener.volume = previousVolume;
        }
        else
        {
            previousVolume = AudioListener.volume;
            AudioListener.volume = 0;
        }
    }
}