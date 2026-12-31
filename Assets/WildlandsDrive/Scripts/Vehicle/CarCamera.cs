using UnityEngine;

namespace WildlandsDrive
{
    public class CarCamera : MonoBehaviour
    {
        [SerializeField] private Transform target;

        [Header("Chase View")]
        [SerializeField] private Vector3 chaseOffset =
            new Vector3(0f, 2.8f, -7f);

        [SerializeField] private float lookHeight = 1.2f;
        [SerializeField] private float smoothTime = 0.15f;
        [SerializeField] private float rotationSpeed = 7f;

        [Header("Cockpit View")]
        [SerializeField] private Transform cockpitAnchor;

        private bool cockpitView;
        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null)
                return;

            if (cockpitView && cockpitAnchor != null)
            {
                transform.SetPositionAndRotation(
                    cockpitAnchor.position,
                    cockpitAnchor.rotation
                );
                return;
            }

            Vector3 desiredPosition =
                target.TransformPoint(chaseOffset);

            Vector3 focus =
                target.position + target.up * lookHeight;

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                smoothTime
            );

            Vector3 direction = focus - transform.position;

            if (direction.sqrMagnitude > 0.01f)
            {
                Quaternion desiredRotation =
                    Quaternion.LookRotation(direction, target.up);

                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    desiredRotation,
                    rotationSpeed * Time.deltaTime
                );
            }
        }

        public void ToggleView()
        {
            if (cockpitAnchor == null)
                return;

            cockpitView = !cockpitView;
        }

        public void SetCockpitView(bool enabled)
        {
            if (cockpitAnchor != null)
                cockpitView = enabled;
        }
    }
}