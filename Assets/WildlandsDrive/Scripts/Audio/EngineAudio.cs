using UnityEngine;

[RequireComponent(typeof(AudioSource))]
namespace WildlandsDrive
{
    public class EngineAudio : MonoBehaviour
    {
        [SerializeField] private CarController car;
        [SerializeField] private AudioClip engineClip;

        [SerializeField] private float idlePitch = 0.7f;
        [SerializeField] private float highPitch = 2.1f;
        [SerializeField] private float volume = 0.8f;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.clip = engineClip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 1f;

            if (engineClip != null)
                source.Play();
        }

        private void Update()
        {
            if (car == null || engineClip == null)
                return;

            float rpm = Mathf.InverseLerp(
                850f, 7000f, car.EngineRPM
            );

            source.pitch = Mathf.Lerp(
                idlePitch, highPitch, rpm
            );

            source.volume = volume *
                Mathf.Lerp(0.5f, 1f, rpm);
        }
    }
}