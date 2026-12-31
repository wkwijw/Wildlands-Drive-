using UnityEngine;

[DisallowMultipleComponent]
public class DrivingHUD : MonoBehaviour
{
    private CarController car;

    public void Initialize(CarController controller)
    {
        car = controller;
    }

    private void OnGUI()
    {
        if (car == null) return;

        GUI.Box(
            new Rect(18f, 16f, 190f, 76f),
            "WILDLAND DRIVES"
        );

        GUI.Label(
            new Rect(30f, 42f, 170f, 24f),
            "SPEED   " + Mathf.RoundToInt(car.SpeedKmh) + " km/h"
        );

        string gearText =
            car.Gear < 0 ? "R" : car.Gear.ToString();

        GUI.Label(
            new Rect(30f, 64f, 170f, 22f),
            "GEAR    " + gearText
        );
    }
}