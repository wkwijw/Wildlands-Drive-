using UnityEngine;

namespace WildlandsDrive
{
    public class GearboxController : MonoBehaviour
    {
        private CarSpecifications specifications;
        private float shiftTimer;
        private float rpmVelocity;

        public int CurrentGear { get; private set; } = 1;
        public bool IsReverse { get; private set; }
        public float EngineRPM { get; private set; } = 850f;

        public string GearLabel =>
            IsReverse ? "R" : CurrentGear.ToString();

        public float DriveRatio
        {
            get
            {
                if (specifications == null)
                    return 1f;

                if (IsReverse)
                {
                    return -specifications.reverseGearRatio *
                           specifications.finalDriveRatio;
                }

                float[] ratios = specifications.gearRatios;

                if (ratios == null || ratios.Length == 0)
                    return specifications.finalDriveRatio;

                int index = Mathf.Clamp(
                    CurrentGear - 1,
                    0,
                    ratios.Length - 1
                );

                return ratios[index] *
                       specifications.finalDriveRatio;
            }
        }

        public void Initialize(CarSpecifications carSpecs)
        {
            specifications = carSpecs;
            CurrentGear = 1;
            IsReverse = false;
            shiftTimer = 0f;

            if (specifications != null)
                EngineRPM = specifications.idleRPM;
        }

        public void SetReverse(bool value)
        {
            if (IsReverse == value)
                return;

            IsReverse = value;
            CurrentGear = 1;
            shiftTimer = 0f;
        }

        public void UpdateGearbox(
            float averageWheelRPM,
            float throttle,
            float speedKmh,
            float deltaTime
        )
        {
            if (specifications == null)
                return;

            float[] ratios = specifications.gearRatios;

            if (ratios == null || ratios.Length == 0)
                return;

            CurrentGear = Mathf.Clamp(
                CurrentGear, 1, ratios.Length
            );

            shiftTimer -= deltaTime;

            float gearRatio = IsReverse
                ? specifications.reverseGearRatio
                : ratios[CurrentGear - 1];

            float calculatedRPM =
                averageWheelRPM *
                gearRatio *
                specifications.finalDriveRatio;

            float lowSpeedRPM = Mathf.Lerp(
                specifications.idleRPM,
                specifications.maxEngineRPM * 0.45f,
                throttle
            );

            float speedBlend = Mathf.InverseLerp(
                0f, 8f, speedKmh
            );

            float targetRPM = Mathf.Lerp(
                lowSpeedRPM,
                Mathf.Max(specifications.idleRPM, calculatedRPM),
                speedBlend
            );

            targetRPM = Mathf.Clamp(
                targetRPM,
                specifications.idleRPM,
                specifications.maxEngineRPM
            );

            EngineRPM = Mathf.SmoothDamp(
                EngineRPM,
                targetRPM,
                ref rpmVelocity,
                0.1f,
                Mathf.Infinity,
                deltaTime
            );

            if (IsReverse || shiftTimer > 0f)
                return;

            if (throttle > 0.15f &&
                EngineRPM >= specifications.shiftUpRPM &&
                CurrentGear < ratios.Length)
            {
                CurrentGear++;
                shiftTimer = specifications.gearShiftDelay;
            }
            else if (
                EngineRPM <= specifications.shiftDownRPM &&
                CurrentGear > 1
            )
            {
                CurrentGear--;
                shiftTimer = specifications.gearShiftDelay;
            }
        }
    }
}