using UnityEngine;
using UnityEngine.UI;

public class SettingsController : MonoBehaviour
{
    public Slider masterSlider;
    public Slider sfxSlider;
    public Toggle muteToggle;

    private void OnEnable()
    {
        if (masterSlider)
        {
            masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
            masterSlider.onValueChanged.RemoveAllListeners();
            masterSlider.onValueChanged.AddListener(val => AudioManager.Instance?.SetMasterVolume(val));
        }

        if (sfxSlider)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
            sfxSlider.onValueChanged.RemoveAllListeners();
            sfxSlider.onValueChanged.AddListener(val => AudioManager.Instance?.SetSFXVolume(val));
        }

        if (muteToggle)
        {
            bool isMuted = PlayerPrefs.GetInt("Muted", 0) == 1;
            muteToggle.isOn = isMuted;
            AudioListener.pause = isMuted;
            muteToggle.onValueChanged.RemoveAllListeners();
            muteToggle.onValueChanged.AddListener(SetMute);
        }
    }

    public void SetMute(bool isMuted)
    {
        AudioListener.pause = isMuted;
        PlayerPrefs.SetInt("Muted", isMuted ? 1 : 0);
    }

    public void CloseSettings()
    {
        gameObject.SetActive(false);
    }
}
