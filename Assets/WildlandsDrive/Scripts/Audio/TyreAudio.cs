using UnityEngine;

namespace WildlandsDrive
{
    [RequireComponent(typeof(AudioSource))]
    public class TyreAudio : MonoBehaviour
    {
        [SerializeField] private CarController car;
        [SerializeField] private AudioClip tyreSquealClip;

        [SerializeField] private float slipThreshold = 0.25f;
        [SerializeField] private float maximumVolume = 0.8f;

        private AudioSource source;

        private void Awake()
        {
            source = GetComponent<AudioSource>();
            source.clip = tyreSquealClip;
            source.loop = true;
            source.playOnAwake = false;
            source.spatialBlend = 1f;

            if (tyreSquealClip != null)
                source.Play();
        }

        private void Update()
        {
            if (car == null || tyreSquealClip == null)
                return;

            float slip = Mathf.Max(
                0f,
                car.AverageTyreSlip - slipThreshold
            );

            source.volume = Mathf.Clamp01(slip) *
                            maximumVolume;

            source.pitch = Mathf.Lerp(
                0.85f, 1.35f, Mathf.Clamp01(slip)
            );
        }
    }
}