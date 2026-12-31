using UnityEngine;

namespace WildlandsDrive
{
    [RequireComponent(typeof(CarController))]
    public class DesktopCarInput : MonoBehaviour
    {
        [SerializeField] private CarCamera cameraRig;

        private CarController car;

        private void Awake()
        {
            car = GetComponent<CarController>();
        }

        private void Update()
        {
            float steering = Input.GetAxisRaw("Horizontal");
            float vertical = Input.GetAxisRaw("Vertical");

            float throttle = Mathf.Clamp01(vertical);
            float brake = Mathf.Clamp01(-vertical);

            float handbrake =
                Input.GetKey(KeyCode.Space) ? 1f : 0f;

            if (Input.GetKeyDown(KeyCode.R))
                car.SetReverse(!car.IsReverseSelected);

            if (cameraRig != null &&
                Input.GetKeyDown(KeyCode.C))
            {
                cameraRig.ToggleView();
            }

            car.SetInput(
                steering,
                throttle,
                brake,
                handbrake
            );
        }
    }
}