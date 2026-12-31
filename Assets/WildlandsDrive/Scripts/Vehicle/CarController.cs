using UnityEngine;

namespace WildlandsDrive
{
    [RequireComponent(typeof(Rigidbody))]
    [RequireComponent(typeof(GearboxController))]
    public class CarController : MonoBehaviour
    {
        [Header("Specifications")]
        [SerializeField] private CarSpecifications specifications;

        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider frontLeft;
        [SerializeField] private WheelCollider frontRight;
        [SerializeField] private WheelCollider rearLeft;
        [SerializeField] private WheelCollider rearRight;

        [Header("Driving Input")]
        [Range(-1f, 1f)] private float steeringInput;
        [Range(0f, 1f)] private float throttleInput;
        [Range(0f, 1f)] private float brakeInput;
        [Range(0f, 1f)] private float handbrakeInput;

        private Rigidbody body;
        private GearboxController gearbox;

        public float SpeedKmh =>
            body != null ? body.velocity.magnitude * 3.6f : 0f;

        public float EngineRPM =>
            gearbox != null ? gearbox.EngineRPM : 0f;

        public int CurrentGear =>
            gearbox != null ? gearbox.CurrentGear : 1;

        public string GearLabel =>
            gearbox != null ? gearbox.GearLabel : "1";

        public bool IsReverseSelected =>
            gearbox != null && gearbox.IsReverse;

        public float AverageTyreSlip { get; private set; }

        private void Awake()
        {
            body = GetComponent<Rigidbody>();
            gearbox = GetComponent<GearboxController>();

            if (specifications == null)
            {
                Debug.LogError(
                    "Car Specifications are missing.",
                    this
                );
                enabled = false;
                return;
            }

            body.mass = specifications.massKg;
            body.centerOfMass =
                specifications.centerOfMassOffset;

            body.interpolation =
                RigidbodyInterpolation.Interpolate;

            body.collisionDetectionMode =
                CollisionDetectionMode.ContinuousDynamic;

            gearbox.Initialize(specifications);
        }

        public void SetInput(
            float steering,
            float throttle,
            float brake,
            float handbrake
        )
        {
            steeringInput = Mathf.Clamp(steering, -1f, 1f);
            throttleInput = Mathf.Clamp01(throttle);
            brakeInput = Mathf.Clamp01(brake);
            handbrakeInput = Mathf.Clamp01(handbrake);
        }

        public void SetReverse(bool reverse)
        {
            if (gearbox == null || SpeedKmh > 3f)
                return;

            gearbox.SetReverse(reverse);
        }

        private void FixedUpdate()
        {
            if (specifications == null || gearbox == null)
                return;

            gearbox.UpdateGearbox(
                GetAverageDrivenWheelRPM(),
                throttleInput,
                SpeedKmh,
                Time.fixedDeltaTime
            );

            ApplySteering();
            ApplyMotorTorque();
            ApplyBrakes();

            ApplyAntiRoll(
                frontLeft,
                frontRight,
                specifications.frontAntiRoll
            );

            ApplyAntiRoll(
                rearLeft,
                rearRight,
                specifications.rearAntiRoll
            );

            float speedMs = body.velocity.magnitude;

            body.AddForce(
                -transform.up *
                specifications.downforce *
                speedMs *
                speedMs,
                ForceMode.Force
            );

            UpdateTyreSlip();
        }

        private void ApplySteering()
        {
            float speedFactor = Mathf.Clamp01(
                SpeedKmh / specifications.maxSpeedKmh
            );

            float steeringFactor = Mathf.Lerp(
                1f,
                specifications.steeringAtTopSpeed,
                speedFactor
            );

            float angle =
                steeringInput *
                specifications.maxSteerAngle *
                steeringFactor;

            if (frontLeft != null)
                frontLeft.steerAngle = angle;

            if (frontRight != null)
                frontRight.steerAngle = angle;
        }

        private void ApplyMotorTorque()
        {
            float throttle = brakeInput > 0.05f
                ? 0f
                : throttleInput;

            float normalizedRPM = Mathf.Clamp01(
                gearbox.EngineRPM /
                specifications.maxEngineRPM
            );

            float curveMultiplier =
                specifications.torqueCurve != null
                ? specifications.torqueCurve.Evaluate(normalizedRPM)
                : 1f;

            float engineTorque =
                specifications.maxEngineTorqueNm *
                curveMultiplier *
                throttle;

            float speedLimiter = 1f;

            if (!gearbox.IsReverse)
            {
                speedLimiter = 1f - Mathf.InverseLerp(
                    specifications.maxSpeedKmh * 0.9f,
                    specifications.maxSpeedKmh,
                    SpeedKmh
                );
            }

            float totalTorque =
                engineTorque *
                gearbox.DriveRatio *
                Mathf.Clamp01(speedLimiter);

            bool frontDriven =
                specifications.driveLayout ==
                    DriveLayout.FrontWheelDrive ||
                specifications.driveLayout ==
                    DriveLayout.AllWheelDrive;

            bool rearDriven =
                specifications.driveLayout ==
                    DriveLayout.RearWheelDrive ||
                specifications.driveLayout ==
                    DriveLayout.AllWheelDrive;

            int count = 0;

            if (frontDriven)
            {
                if (frontLeft != null) count++;
                if (frontRight != null) count++;
            }

            if (rearDriven)
            {
                if (rearLeft != null) count++;
                if (rearRight != null) count++;
            }

            float wheelTorque =
                count > 0 ? totalTorque / count : 0f;

            SetMotor(frontLeft, frontDriven ? wheelTorque : 0f);
            SetMotor(frontRight, frontDriven ? wheelTorque : 0f);
            SetMotor(rearLeft, rearDriven ? wheelTorque : 0f);
            SetMotor(rearRight, rearDriven ? wheelTorque : 0f);
        }

        private void ApplyBrakes()
        {
            float normalBrake =
                brakeInput * specifications.maxBrakeTorque;

            float rearBrake =
                normalBrake +
                handbrakeInput * specifications.handbrakeTorque;

            SetBrake(frontLeft, normalBrake);
            SetBrake(frontRight, normalBrake);
            SetBrake(rearLeft, rearBrake);
            SetBrake(rearRight, rearBrake);
        }

        private void ApplyAntiRoll(
            WheelCollider left,
            WheelCollider right,
            float strength
        )
        {
            if (left == null || right == null || strength <= 0f)
                return;

            bool groundedLeft =
                left.GetGroundHit(out WheelHit hitLeft);

            bool groundedRight =
                right.GetGroundHit(out WheelHit hitRight);

            float travelLeft = 1f;
            float travelRight = 1f;

            if (groundedLeft)
            {
                travelLeft =
                    (-left.transform.InverseTransformPoint(
                        hitLeft.point
                    ).y - left.radius) /
                    Mathf.Max(0.01f, left.suspensionDistance);
            }

            if (groundedRight)
            {
                travelRight =
                    (-right.transform.InverseTransformPoint(
                        hitRight.point
                    ).y - right.radius) /
                    Mathf.Max(0.01f, right.suspensionDistance);
            }

            float force =
                (travelLeft - travelRight) * strength;

            if (groundedLeft)
            {
                body.AddForceAtPosition(
                    left.transform.up * -force,
                    left.transform.position
                );
            }

            if (groundedRight)
            {
                body.AddForceAtPosition(
                    right.transform.up * force,
                    right.transform.position
                );
            }
        }

        private void UpdateTyreSlip()
        {
            float total = 0f;
            int count = 0;

            AddSlip(frontLeft, ref total, ref count);
            AddSlip(frontRight, ref total, ref count);
            AddSlip(rearLeft, ref total, ref count);
            AddSlip(rearRight, ref total, ref count);

            AverageTyreSlip =
                count > 0 ? total / count : 0f;
        }

        private void AddSlip(
            WheelCollider wheel,
            ref float total,
            ref int count
        )
        {
            if (wheel == null ||
                !wheel.GetGroundHit(out WheelHit hit))
                return;

            total += Mathf.Sqrt(
                hit.forwardSlip * hit.forwardSlip +
                hit.sidewaysSlip * hit.sidewaysSlip
            );

            count++;
        }

        private float GetAverageDrivenWheelRPM()
        {
            bool frontDriven =
                specifications.driveLayout ==
                    DriveLayout.FrontWheelDrive ||
                specifications.driveLayout ==
                    DriveLayout.AllWheelDrive;

            bool rearDriven =
                specifications.driveLayout ==
                    DriveLayout.RearWheelDrive ||
                specifications.driveLayout ==
                    DriveLayout.AllWheelDrive;

            float total = 0f;
            int count = 0;

            if (frontDriven)
            {
                AddRPM(frontLeft, ref total, ref count);
                AddRPM(frontRight, ref total, ref count);
            }

            if (rearDriven)
            {
                AddRPM(rearLeft, ref total, ref count);
                AddRPM(rearRight, ref total, ref count);
            }

            return count > 0 ? total / count : 0f;
        }

        private void AddRPM(
            WheelCollider wheel,
            ref float total,
            ref int count
        )
        {
            if (wheel == null)
                return;

            total += Mathf.Abs(wheel.rpm);
            count++;
        }

        private void SetMotor(
            WheelCollider wheel,
            float torque
        )
        {
            if (wheel != null)
                wheel.motorTorque = torque;
        }

        private void SetBrake(
            WheelCollider wheel,
            float torque
        )
        {
            if (wheel != null)
                wheel.brakeTorque = torque;
        }
    }
}