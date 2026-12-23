using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Reusable settings screen, shared by the MainMenu and Game scenes.</summary>
public class SettingsPanel : UIPanel
{
    private const float PreviewInterval = 0.12f;

    [Header("Controls")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Toggle muteToggle;

    [Header("Labels")]
    [SerializeField] private TMP_Text masterValueText;
    [SerializeField] private TMP_Text sfxValueText;

    private float nextPreviewTime;

    public override void Open()
    {
        AudioManager audioManager = AudioManager.Instance;
        if (audioManager != null)
        {
            masterVolumeSlider.SetValueWithoutNotify(audioManager.MasterVolume);
            sfxVolumeSlider.SetValueWithoutNotify(audioManager.SfxVolume);
            muteToggle.SetIsOnWithoutNotify(audioManager.IsMuted);
        }

        RefreshLabels();
        base.Open();
    }

    public override void Close()
    {
        if (IsOpen) PlayerPrefs.Save();
        base.Close();
    }

    public void OnMasterVolumeChanged(float value)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.SetMasterVolume(value);
        RefreshLabels();
    }

    public void OnSfxVolumeChanged(float value)
    {
        RefreshLabels();
        if (AudioManager.Instance == null) return;

        AudioManager.Instance.SetSfxVolume(value);
        if (Time.unscaledTime < nextPreviewTime) return;

        nextPreviewTime = Time.unscaledTime + PreviewInterval;
        AudioManager.Instance.PlayClick();
    }

    public void OnMuteChanged(bool muted)
    {
        if (AudioManager.Instance == null) return;

        AudioManager.Instance.SetMuted(muted);
        AudioManager.Instance.PlayClick();
    }

    private void RefreshLabels()
    {
        masterValueText.text = $"{Mathf.RoundToInt(masterVolumeSlider.value * 100f)}%";
        sfxValueText.text = $"{Mathf.RoundToInt(sfxVolumeSlider.value * 100f)}%";
    }
}
