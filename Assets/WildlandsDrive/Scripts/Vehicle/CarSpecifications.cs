using UnityEngine;

namespace WildlandsDrive
{
    public enum DriveLayout
    {
        FrontWheelDrive,
        RearWheelDrive,
        AllWheelDrive
    }

    [CreateAssetMenu(
        fileName = "CarSpecifications",
        menuName = "Wildland Drives/Car Specifications"
    )]
    public class CarSpecifications : ScriptableObject
    {
        [Header("Identity")]
        public string displayName = "Mountain GT";

        [Header("Engine")]
        [Min(1f)] public float maxEngineTorqueNm = 420f;
        [Min(1000f)] public float maxEngineRPM = 7000f;
        [Min(100f)] public float idleRPM = 850f;
        [Min(1000f)] public float shiftUpRPM = 6400f;
        [Min(500f)] public float shiftDownRPM = 2300f;

        public AnimationCurve torqueCurve =
            new AnimationCurve(
                new Keyframe(0f, 0.75f),
                new Keyframe(0.45f, 1f),
                new Keyframe(1f, 0.78f)
            );

        [Header("Transmission")]
        public DriveLayout driveLayout = DriveLayout.RearWheelDrive;

        [Min(0.1f)] public float finalDriveRatio = 3.4f;
        [Min(0.1f)] public float reverseGearRatio = 3.1f;
        [Min(0f)] public float gearShiftDelay = 0.25f;

        public float[] gearRatios =
        {
            3.2f, 2.15f, 1.55f, 1.2f, 0.95f, 0.78f
        };

        [Header("Performance")]
        [Min(50f)] public float maxSpeedKmh = 230f;
        [Min(500f)] public float maxBrakeTorque = 3000f;
        [Min(500f)] public float handbrakeTorque = 5000f;

        [Header("Steering")]
        [Range(10f, 45f)] public float maxSteerAngle = 32f;
        [Range(0.1f, 1f)]
        public float steeringAtTopSpeed = 0.4f;

        [Header("Stability")]
        [Min(0f)] public float frontAntiRoll = 7000f;
        [Min(0f)] public float rearAntiRoll = 7000f;
        [Min(0f)] public float downforce = 0.3f;

        [Header("Vehicle Weight")]
        [Min(500f)] public float massKg = 1450f;

        public Vector3 centerOfMassOffset =
            new Vector3(0f, -0.35f, 0f);
    }
}