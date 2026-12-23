using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    [Header("Panels")]
    public GameObject settingsPanel;

    [Header("Sliders")]
    public Slider masterSlider;
    public Slider sfxSlider;

    private void Start()
    {
        if (settingsPanel) settingsPanel.SetActive(false);

        if (masterSlider)
        {
            masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
            masterSlider.onValueChanged.AddListener(val => AudioManager.Instance?.SetMasterVolume(val));
        }

        if (sfxSlider)
        {
            sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 1f);
            sfxSlider.onValueChanged.AddListener(val => AudioManager.Instance?.SetSFXVolume(val));
        }
    }

    public void PlayGame() => SceneManager.LoadScene("Game");

    public void OpenSettings()
    {
        if (settingsPanel) settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel) settingsPanel.SetActive(false);
    }

    public void QuitGame()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}