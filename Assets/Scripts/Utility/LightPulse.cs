using UnityEngine;

[RequireComponent(typeof(Light))]
public class LightPulse : MonoBehaviour
{
    public float basePulseSpeed = 1.5f;
    public float pulseSpeedVariance = 0.5f;

    public float baseMinIntensity = 0.5f;
    public float baseMaxIntensity = 2f;
    public float intensityJitter = 0.2f;  // Max variation on min/max

    private Light pointLight;
    private float randomOffset;
    private float pulseSpeed;

    void Start()
    {
        pointLight = GetComponent<Light>();

        // Offset so each light instance feels unique
        randomOffset = Random.Range(0f, 100f);

        // Add randomness to pulse speed
        pulseSpeed = basePulseSpeed + Random.Range(-pulseSpeedVariance, pulseSpeedVariance);
    }

    void Update()
    {
        float time = Time.time + randomOffset;

        float t = (Mathf.Sin(time * pulseSpeed) + 1f) / 2f;

        // Jitter min/max intensity for an organic effect
        float minIntensity = baseMinIntensity + Mathf.PerlinNoise(time * 0.3f, 0f) * intensityJitter;
        float maxIntensity = baseMaxIntensity + Mathf.PerlinNoise(0f, time * 0.3f) * intensityJitter;

        pointLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, t);
    }
}
