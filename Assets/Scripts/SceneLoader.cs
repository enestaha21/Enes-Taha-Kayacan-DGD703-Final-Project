using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Single entry point for scene changes. Always restores Time.timeScale.</summary>
public static class SceneLoader
{
    public const string MainMenu = "MainMenu";
    public const string Game = "Game";

    // Short pause so the button punch is visible before the scene changes.
    private const float LoadDelay = 0.18f;

    public static bool IsLoading { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        IsLoading = false;
        Time.timeScale = 1f;
    }

    public static void Load(string sceneName)
    {
        if (IsLoading) return;

        IsLoading = true;
        DOVirtual.DelayedCall(LoadDelay, () =>
        {
            IsLoading = false;
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }, ignoreTimeScale: true);
    }
}
