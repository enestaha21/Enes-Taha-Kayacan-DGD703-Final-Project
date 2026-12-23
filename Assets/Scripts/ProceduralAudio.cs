using UnityEngine;

/// <summary>Generates simple clips in code, used whenever no audio file is assigned.</summary>
public static class ProceduralAudio
{
    private const int SampleRate = 44100;
    private const float Tau = Mathf.PI * 2f;

    public static AudioClip CreateClick()
    {
        return Create("ProceduralClick", 0.08f, t => Mathf.Sin(Tau * 1200f * t) * Mathf.Exp(-t * 60f) * 0.5f);
    }

    public static AudioClip CreateShoot()
    {
        // Falling chirp from 1100 Hz.
        return Create("ProceduralShoot", 0.16f,
            t => Mathf.Sin(Tau * (1100f * t - 2600f * t * t)) * Mathf.Exp(-t * 22f) * 0.4f);
    }

    public static AudioClip CreateHit()
    {
        return Create("ProceduralHit", 0.3f,
            t => (Mathf.Sin(Tau * 85f * t) * 0.7f + Random.Range(-0.3f, 0.3f)) * Mathf.Exp(-t * 14f));
    }

    public static AudioClip CreateExplosion()
    {
        return Create("ProceduralExplosion", 0.5f,
            t => (Random.Range(-0.6f, 0.6f) + Mathf.Sin(Tau * 60f * t) * 0.4f) * Mathf.Exp(-t * 9f));
    }

    public static AudioClip CreateAmbientLoop()
    {
        // Every frequency completes whole cycles in 8 seconds, so the loop is seamless.
        return Create("ProceduralAmbient", 8f, t =>
        {
            float swell = 0.65f + 0.35f * Mathf.Sin(Tau * 0.125f * t);
            float pad = Mathf.Sin(Tau * 55f * t) + 0.6f * Mathf.Sin(Tau * 82.5f * t) + 0.35f * Mathf.Sin(Tau * 110.25f * t);
            return pad * swell * 0.25f;
        });
    }

    private static AudioClip Create(string clipName, float duration, System.Func<float, float> wave)
    {
        float[] samples = new float[Mathf.CeilToInt(duration * SampleRate)];
        for (int i = 0; i < samples.Length; i++)
        {
            samples[i] = Mathf.Clamp(wave(i / (float)SampleRate), -1f, 1f);
        }

        AudioClip clip = AudioClip.Create(clipName, samples.Length, 1, SampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
