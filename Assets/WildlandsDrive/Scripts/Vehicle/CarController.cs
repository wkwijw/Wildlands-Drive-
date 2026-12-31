using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[DisallowMultipleComponent]
public class CarController : MonoBehaviour
{
    [Header("Driving")]
    [Min(100f)] public float motorTorque = 1800f;
    [Min(10f)] public float brakeTorque = 3500f;
    [Range(10f, 45f)] public float maximumSteerAngle = 30f;
    [Min(0f)] public float downforce = 30f;

    private Rigidbody body;
    private WheelCollider[] wheelColliders;
    private Transform[] wheelVisuals;

    private float steeringInput;
    private float throttleInput;
    private float brakeInput;

    private bool reverseInput;
    private bool handbrakeInput;

    public float SpeedKmh =>
        body == null ? 0f : body.velocity.magnitude * 3.6f;

    public float EngineRPM
    {
        get
        {
            float speedFactor = Mathf.Clamp01(SpeedKmh / 220f);

            float rpmFactor = Mathf.Clamp01(
                speedFactor * 0.72f + throttleInput * 0.28f
            );

            return Mathf.Lerp(850f, 7600f, rpmFactor);
        }
    }

    public int Gear
    {
        get
        {
            if (reverseInput) return -1;
            if (SpeedKmh < 12f) return 1;
            if (SpeedKmh < 38f) return 2;
            if (SpeedKmh < 72f) return 3;
            if (SpeedKmh < 115f) return 4;
            if (SpeedKmh < 165f) return 5;

            return 6;
        }
    }

    private void Awake()
    {
        body = GetComponent<Rigidbody>();

        body.mass = 1450f;
        body.centerOfMass = new Vector3(0f, -0.45f, 0f);
        body.interpolation = RigidbodyInterpolation.Interpolate;
        body.collisionDetectionMode =
            CollisionDetectionMode.Continuous;
    }

    public void Initialize(
        WheelCollider[] colliders,
        Transform[] visuals)
    {
        wheelColliders = colliders;
        wheelVisuals = visuals;
    }

    public void SetControls(
        float steering,
        float throttle,
        float brake,
        bool reverse,
        bool handbrake)
    {
        steeringInput = Mathf.Clamp(steering, -1f, 1f);
        throttleInput = Mathf.Clamp01(throttle);
        brakeInput = Mathf.Clamp01(brake);

        reverseInput = reverse && SpeedKmh < 8f;
        handbrakeInput = handbrake;
    }

    private void FixedUpdate()
    {
        if (wheelColliders == null ||
            wheelColliders.Length < 4)
            return;

        float steer = steeringInput * maximumSteerAngle;

        wheelColliders[0].steerAngle = steer;
        wheelColliders[1].steerAngle = steer;

        float direction = reverseInput ? -1f : 1f;

        float driveTorque =
            throttleInput * motorTorque * direction;

        wheelColliders[2].motorTorque = driveTorque;
        wheelColliders[3].motorTorque = driveTorque;

        float braking = brakeInput * brakeTorque;

        if (handbrakeInput)
            braking = brakeTorque * 1.8f;

        for (int i = 0; i < wheelColliders.Length; i++)
        {
            wheelColliders[i].brakeTorque = braking;
        }

        body.AddForce(
            -transform.up * (downforce * body.velocity.magnitude),
            ForceMode.Force
        );
    }

    private void LateUpdate()
    {
        if (wheelColliders == null || wheelVisuals == null)
            return;

        int count = Mathf.Min(
            wheelColliders.Length,
            wheelVisuals.Length
        );

        for (int i = 0; i < count; i++)
        {
            if (wheelColliders[i] == null ||
                wheelVisuals[i] == null)
                continue;

            wheelColliders[i].GetWorldPose(
                out Vector3 position,
                out Quaternion rotation
            );

            wheelVisuals[i].SetPositionAndRotation(
                position,
                rotation
            );
        }
    }
}