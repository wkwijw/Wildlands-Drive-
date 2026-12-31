using UnityEngine;

[DisallowMultipleComponent]
public class CarInput : MonoBehaviour
{
    private CarController car;
    private CarCamera carCamera;

    private bool guiLeft;
    private bool guiRight;
    private bool guiAccelerate;
    private bool guiBrake;
    private bool guiReverse;
    private bool guiHandbrake;

    public void Initialize(
        CarController controller,
        CarCamera cameraController)
    {
        car = controller;
        carCamera = cameraController;
    }

    private void Update()
    {
        if (car == null) return;

        ReadTouchControls();

        float keyboardSteer = 0f;
        float keyboardThrottle = 0f;
        float keyboardBrake = 0f;

        if (Input.GetKey(KeyCode.LeftArrow) ||
            Input.GetKey(KeyCode.A))
            keyboardSteer -= 1f;

        if (Input.GetKey(KeyCode.RightArrow) ||
            Input.GetKey(KeyCode.D))
            keyboardSteer += 1f;

        if (Input.GetKey(KeyCode.UpArrow) ||
            Input.GetKey(KeyCode.W))
            keyboardThrottle = 1f;

        if (Input.GetKey(KeyCode.DownArrow) ||
            Input.GetKey(KeyCode.S))
            keyboardBrake = 1f;

        float guiSteer =
            (guiRight ? 1f : 0f) -
            (guiLeft ? 1f : 0f);

        float steer =
            Mathf.Abs(guiSteer) > 0.01f
            ? guiSteer
            : keyboardSteer;

        bool reverseHeld =
            guiReverse || Input.GetKey(KeyCode.R);

        float throttle = reverseHeld
            ? (car.SpeedKmh < 8f ? 1f : 0f)
            : (guiAccelerate ? 1f : keyboardThrottle);

        float brake =
            guiBrake ||
            (reverseHeld && car.SpeedKmh >= 8f)
            ? 1f
            : keyboardBrake;

        bool handbrake =
            guiHandbrake || Input.GetKey(KeyCode.Space);

        car.SetControls(
            steer,
            throttle,
            brake,
            reverseHeld,
            handbrake
        );

        if (Input.GetKeyDown(KeyCode.C) &&
            carCamera != null)
        {
            carCamera.ToggleView();
        }
    }

    private void ReadTouchControls()
    {
        float buttonWidth =
            Mathf.Clamp(Screen.width * 0.12f, 76f, 130f);

        float buttonHeight =
            Mathf.Clamp(Screen.height * 0.16f, 62f, 105f);

        float bottom =
            Screen.height - buttonHeight - 22f;

        float leftX = 22f;
        float rightX = Screen.width - buttonWidth - 22f;

        Rect leftRect =
            new Rect(leftX, bottom, buttonWidth, buttonHeight);

        Rect rightRect =
            new Rect(
                leftX + buttonWidth + 12f,
                bottom,
                buttonWidth,
                buttonHeight
            );

        Rect accelerateRect =
            new Rect(
                rightX,
                bottom,
                buttonWidth,
                buttonHeight
            );

        Rect brakeRect =
            new Rect(
                rightX,
                bottom - buttonHeight - 12f,
                buttonWidth,
                buttonHeight
            );

        Rect reverseRect =
            new Rect(
                rightX - buttonWidth - 12f,
                bottom,
                buttonWidth,
                buttonHeight
            );

        Rect handbrakeRect =
            new Rect(
                rightX - buttonWidth - 12f,
                bottom - buttonHeight - 12f,
                buttonWidth,
                buttonHeight
            );

        guiLeft = false;
        guiRight = false;
        guiAccelerate = false;
        guiBrake = false;
        guiReverse = false;
        guiHandbrake = false;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Vector2 point = Input.GetTouch(i).position;
            point.y = Screen.height - point.y;

            ApplyPointToControls(
                point,
                leftRect,
                rightRect,
                accelerateRect,
                brakeRect,
                reverseRect,
                handbrakeRect
            );
        }

        if (Input.GetMouseButton(0))
        {
            Vector2 point = Input.mousePosition;
            point.y = Screen.height - point.y;

            ApplyPointToControls(
                point,
                leftRect,
                rightRect,
                accelerateRect,
                brakeRect,
                reverseRect,
                handbrakeRect
            );
        }
    }

    private void ApplyPointToControls(
        Vector2 point,
        Rect left,
        Rect right,
        Rect accelerate,
        Rect brake,
        Rect reverse,
        Rect handbrake)
    {
        if (left.Contains(point)) guiLeft = true;
        if (right.Contains(point)) guiRight = true;
        if (accelerate.Contains(point)) guiAccelerate = true;
        if (brake.Contains(point)) guiBrake = true;
        if (reverse.Contains(point)) guiReverse = true;
        if (handbrake.Contains(point)) guiHandbrake = true;
    }

    private void OnGUI()
    {
        if (car == null) return;

        float buttonWidth =
            Mathf.Clamp(Screen.width * 0.12f, 76f, 130f);

        float buttonHeight =
            Mathf.Clamp(Screen.height * 0.16f, 62f, 105f);

        float bottom =
            Screen.height - buttonHeight - 22f;

        float leftX = 22f;
        float rightX = Screen.width - buttonWidth - 22f;

        GUI.Box(
            new Rect(leftX, bottom, buttonWidth, buttonHeight),
            "◀"
        );

        GUI.Box(
            new Rect(
                leftX + buttonWidth + 12f,
                bottom,
                buttonWidth,
                buttonHeight
            ),
            "▶"
        );

        GUI.Box(
            new Rect(rightX, bottom, buttonWidth, buttonHeight),
            "ACCEL"
        );

        GUI.Box(
            new Rect(
                rightX,
                bottom - buttonHeight - 12f,
                buttonWidth,
                buttonHeight
            ),
            "BRAKE"
        );

        GUI.Box(
            new Rect(
                rightX - buttonWidth - 12f,
                bottom,
                buttonWidth,
                buttonHeight
            ),
            "REVERSE"
        );

        GUI.Box(
            new Rect(
                rightX - buttonWidth - 12f,
                bottom - buttonHeight - 12f,
                buttonWidth,
                buttonHeight
            ),
            "HANDBRAKE"
        );

        if (GUI.Button(
            new Rect(Screen.width - 118f, 18f, 96f, 42f),
            "CAMERA (C)"
        ))
        {
            if (carCamera != null)
                carCamera.ToggleView();
        }
    }
}