using UnityEngine;
using UnityEngine.Rendering.Universal;

[RequireComponent(typeof(Light2D))]
public class CampfireFlicker : MonoBehaviour
{
    [Header("Intensity Flicker")]
    [SerializeField] private float minIntensity = 1.5f;
    [SerializeField] private float maxIntensity = 2.1f;

    [Header("Radius Flicker")]
    [SerializeField] private float baseOuterRadius = 4.5f;
    [SerializeField] private float radiusVariance = 0.25f;

    [Header("Speed")]
    [SerializeField] private float flickerSpeed = 6f;

    private Light2D fireLight;
    private float noiseOffset;

    private void Awake()
    {
        fireLight = GetComponent<Light2D>();
        // Random offset so multiple campfires don't flicker identically
        noiseOffset = Random.Range(0f, 100f);
    }

    private void Update()
    {
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, noiseOffset);

        fireLight.intensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        fireLight.pointLightOuterRadius = baseOuterRadius + (noise - 0.5f) * 2f * radiusVariance;
    }
}