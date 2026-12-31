using UnityEngine;

namespace WildlandsDrive
{
    public class MobileCarInput : MonoBehaviour
    {
        [SerializeField] private CarController car;

        private float steering;
        private float throttle;
        private float brake;
        private float handbrake;

        public void SetSteering(float value)
        {
            steering = Mathf.Clamp(value, -1f, 1f);
        }

        public void SetThrottle(bool pressed)
        {
            throttle = pressed ? 1f : 0f;
        }

        public void SetBrake(bool pressed)
        {
            brake = pressed ? 1f : 0f;
        }

        public void SetHandbrake(bool pressed)
        {
            handbrake = pressed ? 1f : 0f;
        }

        public void ToggleReverse()
        {
            if (car != null)
                car.SetReverse(!car.IsReverseSelected);
        }

        private void Update()
        {
            if (car == null)
                return;

            car.SetInput(
                steering,
                throttle,
                brake,
                handbrake
            );
        }

        private void OnDisable()
        {
            steering = 0f;
            throttle = 0f;
            brake = 0f;
            handbrake = 0f;

            if (car != null)
                car.SetInput(0f, 0f, 0f, 0f);
        }
    }
}