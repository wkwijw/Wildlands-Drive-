using UnityEngine;

namespace WildlandsDrive
{
    [System.Serializable]
    public class WheelVisualBinding
    {
        public WheelCollider wheelCollider;
        public Transform wheelMesh;
    }

    public class WheelController : MonoBehaviour
    {
        [SerializeField] private WheelVisualBinding[] wheels;

        private void LateUpdate()
        {
            if (wheels == null)
                return;

            foreach (WheelVisualBinding wheel in wheels)
            {
                if (wheel == null ||
                    wheel.wheelCollider == null ||
                    wheel.wheelMesh == null)
                    continue;

                wheel.wheelCollider.GetWorldPose(
                    out Vector3 position,
                    out Quaternion rotation
                );

                wheel.wheelMesh.SetPositionAndRotation(
                    position,
                    rotation
                );
            }
        }
    }
}