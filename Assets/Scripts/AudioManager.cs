using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    private AudioSource ambienceSource;
    private AudioSource sfxSource;

    private AudioClip coinClip;
    private AudioClip jumpClip;
    private AudioClip collisionClip;
    private AudioClip clickClip;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeAudio();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void InitializeAudio()
    {
        ambienceSource = gameObject.AddComponent<AudioSource>();
        ambienceSource.loop = true;
        ambienceSource.volume = 0.2f;

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.volume = 0.8f;

        coinClip = CreateCoinClip();
        jumpClip = CreateJumpClip();
        collisionClip = CreateCollisionClip();
        clickClip = CreateClickClip();

        ambienceSource.clip = CreateAmbienceClip();
        ambienceSource.Play();
    }

    public void PlayCoinSound()
    {
        if (sfxSource && coinClip) sfxSource.PlayOneShot(coinClip);
    }

    public void PlayJumpSound()
    {
        if (sfxSource && jumpClip) sfxSource.PlayOneShot(jumpClip);
    }

    public void PlayCollisionSound()
    {
        if (sfxSource && collisionClip) sfxSource.PlayOneShot(collisionClip);
    }

    public void PlayClickSound()
    {
        if (sfxSource && clickClip) sfxSource.PlayOneShot(clickClip);
    }

    private AudioClip CreateCoinClip()
    {
        int sampleRate = 44100;
        float duration = 0.2f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            // Coin sound: high frequency arpeggio
            float freq = t < 0.08f ? 987.77f : 1318.51f; // B5 to E6
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Exp(-15f * t);
        }

        AudioClip clip = AudioClip.Create("CoinCollect", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip CreateJumpClip()
    {
        int sampleRate = 44100;
        float duration = 0.25f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            // Jump sound: frequency sweep upwards
            float freq = Mathf.Lerp(150f, 400f, t / duration);
            samples[i] = Mathf.Sin(2f * Mathf.PI * freq * t) * Mathf.Exp(-6f * t);
        }

        AudioClip clip = AudioClip.Create("Jump", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip CreateCollisionClip()
    {
        int sampleRate = 44100;
        float duration = 0.4f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];
        System.Random rand = new System.Random();

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            // Noise mixed with low frequency sine
            float whiteNoise = (float)(rand.NextDouble() * 2.0 - 1.0);
            float lowFreq = Mathf.Sin(2f * Mathf.PI * 60f * t);
            samples[i] = (whiteNoise * 0.4f + lowFreq * 0.6f) * Mathf.Exp(-8f * t);
        }

        AudioClip clip = AudioClip.Create("Collision", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip CreateClickClip()
    {
        int sampleRate = 44100;
        float duration = 0.05f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            samples[i] = Mathf.Sin(2f * Mathf.PI * 1000f * t) * Mathf.Exp(-50f * t);
        }

        AudioClip clip = AudioClip.Create("Click", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }

    private AudioClip CreateAmbienceClip()
    {
        // Simple ambient hum
        int sampleRate = 22050;
        float duration = 2.0f;
        int sampleCount = (int)(sampleRate * duration);
        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float t = (float)i / sampleRate;
            samples[i] = (Mathf.Sin(2f * Mathf.PI * 65.41f * t) * 0.5f + Mathf.Sin(2f * Mathf.PI * 110f * t) * 0.3f) * 0.1f;
        }

        AudioClip clip = AudioClip.Create("CityAmbience", sampleCount, 1, sampleRate, false);
        clip.SetData(samples, 0);
        return clip;
    }
}
