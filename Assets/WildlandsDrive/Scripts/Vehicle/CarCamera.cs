using UnityEngine;

[DisallowMultipleComponent]
public class CarCamera : MonoBehaviour
{
    public Transform target;

    public float followSmoothness = 7f;
    public float rotationSmoothness = 8f;

    public Vector3 chaseOffset =
        new Vector3(0f, 3.8f, -8f);

    public Vector3 cockpitOffset =
        new Vector3(0f, 1.25f, 0.42f);

    private bool cockpitView;

    public void Initialize(Transform followTarget)
    {
        target = followTarget;
    }

    public void ToggleView()
    {
        cockpitView = !cockpitView;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition;
        Quaternion desiredRotation;

        if (cockpitView)
        {
            desiredPosition =
                target.TransformPoint(cockpitOffset);

            desiredRotation = target.rotation;
        }
        else
        {
            desiredPosition =
                target.TransformPoint(chaseOffset);

            Vector3 lookPoint =
                target.position +
                Vector3.up * 1.1f +
                target.forward * 3f;

            Vector3 direction =
                lookPoint - desiredPosition;

            desiredRotation =
                direction.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(
                    direction.normalized,
                    Vector3.up
                )
                : target.rotation;
        }

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            Time.deltaTime * followSmoothness
        );

        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            desiredRotation,
            Time.deltaTime * rotationSmoothness
        );
    }
}