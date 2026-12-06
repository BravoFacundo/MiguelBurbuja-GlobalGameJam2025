using UnityEngine;

// Small constant shake on the fan sprite, so it looks on even though its blades don't spin.
public class FanVibration : MonoBehaviour
{
    [Header("Vibration")]
    [SerializeField] float amplitude = 0.03f;
    [SerializeField] float frequency = 30f;
    [Tooltip("Small rotation shake in degrees.")]
    [SerializeField] float rotationAmplitude = 1f;

    private Vector3 basePosition;
    private Quaternion baseRotation;
    private float seed;

    private void Awake()
    {
        basePosition = transform.localPosition;
        baseRotation = transform.localRotation;
        seed = Random.value * 100f;
    }

    private void Update()
    {
        float time = Time.time * frequency;
        float x = Mathf.PerlinNoise(seed, time) * 2f - 1f;
        float y = Mathf.PerlinNoise(seed + 31.7f, time) * 2f - 1f;
        float angle = Mathf.PerlinNoise(seed + 57.3f, time) * 2f - 1f;

        transform.localPosition = basePosition + new Vector3(x, y, 0f) * amplitude;
        transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, angle * rotationAmplitude);
    }
}
