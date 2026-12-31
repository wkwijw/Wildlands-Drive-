using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[DisallowMultipleComponent]
public class EngineAudio : MonoBehaviour
{
    [Range(0f, 1f)] public float volume = 0.55f;
    public float lowPitch = 0.75f;
    public float highPitch = 1.9f;

    private AudioSource source;
    private CarController car;

    public void Initialize(
        CarController controller,
        AudioClip recordedEngineClip = null)
    {
        car = controller;

        if (source == null)
            source = GetComponent<AudioSource>();

        source.clip =
            recordedEngineClip != null
            ? recordedEngineClip
            : CreateSyntheticEngineLoop();

        source.loop = true;
        source.playOnAwake = false;
        source.spatialBlend = 0f;
        source.volume = volume;

        if (!source.isPlaying)
            source.Play();
    }

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        car = GetComponent<CarController>();
    }

    private void Update()
    {
        if (source == null || car == null)
            return;

        float rpm = Mathf.InverseLerp(
            850f,
            7600f,
            car.EngineRPM
        );

        source.pitch = Mathf.Lerp(
            lowPitch,
            highPitch,
            rpm
        );

        source.volume =
            volume * (0.65f + rpm * 0.35f);
    }

    private AudioClip CreateSyntheticEngineLoop()
    {
        const int sampleRate = 44100;
        const int sampleCount = 44100;

        float[] samples = new float[sampleCount];

        for (int i = 0; i < sampleCount; i++)
        {
            float time = (float)i / sampleRate;
            float phase = 2f * Mathf.PI * 58f * time;

            float sound =
                Mathf.Sin(phase) * 0.22f +
                Mathf.Sin(phase * 2f) * 0.12f +
                Mathf.Sin(phase * 3f) * 0.06f +
                Mathf.Sin(phase * 4f) * 0.035f;

            samples[i] = sound * 0.7f;
        }

        AudioClip clip = AudioClip.Create(
            "Synthetic Engine Loop",
            sampleCount,
            1,
            sampleRate,
            false
        );

        clip.SetData(samples, 0);

        return clip;
    }
}