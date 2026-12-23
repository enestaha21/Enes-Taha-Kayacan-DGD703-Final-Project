using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Source")]
    public AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip buttonClickClip;
    public AudioClip shootClip;
    public AudioClip explosionClip;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadVolumes();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void LoadVolumes()
    {
        float master = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float sfx = PlayerPrefs.GetFloat("SFXVolume", 1f);
        SetMasterVolume(master);
        SetSFXVolume(sfx);
    }

    public void SetMasterVolume(float value)
    {
        AudioListener.volume = value;
        PlayerPrefs.SetFloat("MasterVolume", value);
    }

    public void SetSFXVolume(float value)
    {
        if (sfxSource != null) sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
    }

    public void PlayButtonClick()
    {
        if (sfxSource && buttonClickClip) sfxSource.PlayOneShot(buttonClickClip);
    }

    public void PlayShoot()
    {
        if (sfxSource && shootClip) sfxSource.PlayOneShot(shootClip);
    }

    public void PlayExplosion()
    {
        if (sfxSource && explosionClip) sfxSource.PlayOneShot(explosionClip);
    }
}
