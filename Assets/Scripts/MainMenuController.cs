using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Button handlers for the main menu.</summary>
public class MainMenuController : MonoBehaviour
{
    [SerializeField] private SettingsPanel settingsPanel;

    private void Awake()
    {
        Time.timeScale = 1f;
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) settingsPanel.Close();
    }

    public void Play()
    {
        SceneLoader.Load(SceneLoader.Game);
    }

    public void OpenSettings()
    {
        settingsPanel.Open();
    }

    public void Quit()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
