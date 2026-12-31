using UnityEngine;

[DisallowMultipleComponent]
public class DayNightCycle : MonoBehaviour
{
    [Min(60f)] public float fullDayLengthSeconds = 900f;
    public float startTime01 = 0.28f;

    private Light sun;
    private float timeOfDay;

    public void Initialize(Light sunLight)
    {
        sun = sunLight;
        timeOfDay = Mathf.Repeat(startTime01, 1f);

        UpdateLighting();
    }

    private void Update()
    {
        if (sun == null) return;

        timeOfDay = Mathf.Repeat(
            timeOfDay + Time.deltaTime / fullDayLengthSeconds,
            1f
        );

        UpdateLighting();
    }

    private void UpdateLighting()
    {
        float angle = timeOfDay * 360f - 90f;

        sun.transform.rotation =
            Quaternion.Euler(angle, 155f, 0f);

        float daylight = Mathf.Clamp01(
            Mathf.Sin(timeOfDay * Mathf.PI * 2f) * 0.85f + 0.25f
        );

        sun.intensity =
            Mathf.Lerp(0.08f, 1.15f, daylight);

        RenderSettings.ambientLight = Color.Lerp(
            new Color(0.035f, 0.045f, 0.09f),
            new Color(0.48f, 0.52f, 0.58f),
            daylight
        );
    }
}