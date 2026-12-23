using UnityEngine;

/// <summary>Persistent audio hub. Stores volume settings and plays every sound.</summary>
[DefaultExecutionOrder(-100)]
public class AudioManager : MonoBehaviour
{
    private const string MasterKey = "MasterVolume";
    private const string SfxKey = "SFXVolume";
    private const string MuteKey = "Muted";

    [Header("Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Clips (empty = generated in code)")]
    [SerializeField] private AudioClip clickClip;
    [SerializeField] private AudioClip shootClip;
    [SerializeField] private AudioClip hitClip;
    [SerializeField] private AudioClip explosionClip;
    [SerializeField] private AudioClip musicClip;

    [Header("Mix")]
    [SerializeField, Range(0f, 1f)] private float shootLevel = 0.3f;
    [SerializeField, Range(0f, 1f)] private float explosionLevel = 0.6f;

    public static AudioManager Instance { get; private set; }

    public float MasterVolume { get; private set; }
    public float SfxVolume { get; private set; }
    public bool IsMuted { get; private set; }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Instance = null;
    }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (clickClip == null) clickClip = ProceduralAudio.CreateClick();
        if (shootClip == null) shootClip = ProceduralAudio.CreateShoot();
        if (hitClip == null) hitClip = ProceduralAudio.CreateHit();
        if (explosionClip == null) explosionClip = ProceduralAudio.CreateExplosion();
        if (musicClip == null) musicClip = ProceduralAudio.CreateAmbientLoop();

        MasterVolume = PlayerPrefs.GetFloat(MasterKey, 0.8f);
        SfxVolume = PlayerPrefs.GetFloat(SfxKey, 0.8f);
        IsMuted = PlayerPrefs.GetInt(MuteKey, 0) == 1;
        ApplyVolumes();

        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.Play();
    }

    public void SetMasterVolume(float value)
    {
        MasterVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(MasterKey, MasterVolume);
        ApplyVolumes();
    }

    public void SetSfxVolume(float value)
    {
        SfxVolume = Mathf.Clamp01(value);
        PlayerPrefs.SetFloat(SfxKey, SfxVolume);
        ApplyVolumes();
    }

    public void SetMuted(bool muted)
    {
        IsMuted = muted;
        PlayerPrefs.SetInt(MuteKey, muted ? 1 : 0);
        ApplyVolumes();
    }

    public void PlayClick() => sfxSource.PlayOneShot(clickClip);
    public void PlayShoot() => sfxSource.PlayOneShot(shootClip, shootLevel);
    public void PlayHit() => sfxSource.PlayOneShot(hitClip);
    public void PlayExplosion() => sfxSource.PlayOneShot(explosionClip, explosionLevel);

    private void ApplyVolumes()
    {
        AudioListener.volume = IsMuted ? 0f : MasterVolume;
        sfxSource.volume = SfxVolume;
    }
}
