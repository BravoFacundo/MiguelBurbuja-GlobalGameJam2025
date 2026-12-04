using UnityEngine;

// Subtle air streaks blowing out of the fan (replaces the old wind sprite).
// Constant speed and fixed lifetime, spawned close to the fan's center at the start of the Area hitbox.
public class WindParticles : MonoBehaviour
{
    [Header("Streaks")]
    [SerializeField] float lifetime = 0.5f;
    [SerializeField] float speed = 6f;
    [Tooltip("Streaks per second.")]
    [SerializeField] float rate = 8f;
    [SerializeField] float width = 0.15f;
    [Tooltip("Streak length based on its speed.")]
    [SerializeField] float stretch = 0.12f;
    [Range(0f, 1f)] [SerializeField] float opacity = 0.2f;
    [Tooltip("Max sideways distance from the fan's center where streaks spawn.")]
    [SerializeField] float spawnRadius = 0.8f;
    [Tooltip("Part of the life spent fading in.")]
    [Range(0f, 0.5f)] [SerializeField] float fadeIn = 0.1f;
    [Tooltip("Part of the life spent fading out, so it disappears before the area ends.")]
    [Range(0f, 0.5f)] [SerializeField] float fadeOut = 0.25f;
    [SerializeField] int sortingOrder = -3;

    [Header("References")]
    [Tooltip("Only used to know how far the wind reaches.")]
    [SerializeField] BoxCollider2D area;
    [SerializeField] Material material;

    private const float LengthScale = 2f;

    private void Start() => CreateParticles();

    private void CreateParticles()
    {
        // Where the hitbox starts and ends along the wind (local up of this object)
        Transform areaTransform = area.transform;
        float areaLength = area.size.y * areaTransform.localScale.y;
        float areaCenter = areaTransform.localPosition.y + area.offset.y * areaTransform.localScale.y;
        float areaStart = areaCenter - areaLength * 0.5f;
        float streakLength = width * LengthScale + speed * stretch;

        GameObject particlesObject = new("WindParticles");
        particlesObject.transform.SetParent(transform, false);
        ParticleSystem particles = particlesObject.AddComponent<ParticleSystem>();
        particles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear); // Configure before playing

        var main = particles.main;
        main.loop = true;
        main.prewarm = true;
        main.startSpeed = 0f;
        main.startLifetime = lifetime;
        main.startSize = width;
        main.startColor = new Color(1f, 1f, 1f, opacity);
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.maxParticles = 200;

        var emission = particles.emission;
        emission.rateOverTime = rate;

        // Spawn on a short line across the fan's center
        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.position = new Vector3(0f, areaStart + streakLength * 0.5f, 0f);
        shape.scale = new Vector3(spawnRadius * 2f, 0f, 0f);

        var velocity = particles.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(0f, 0f);
        velocity.y = new ParticleSystem.MinMaxCurve(speed, speed); // Constant: every streak ends at the same place
        velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

        var color = particles.colorOverLifetime;
        color.enabled = true;
        Gradient fade = new();
        fade.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, fadeIn), new GradientAlphaKey(1f, 1f - fadeOut), new GradientAlphaKey(0f, 1f) });
        color.color = fade;

        var particleRenderer = particlesObject.GetComponent<ParticleSystemRenderer>();
        particleRenderer.renderMode = ParticleSystemRenderMode.Stretch;
        particleRenderer.lengthScale = LengthScale;
        particleRenderer.velocityScale = stretch;
        particleRenderer.sortingOrder = sortingOrder;
        particleRenderer.material = new Material(material) { mainTexture = CreateSoftDot() };

        particles.Play();
    }

    // Round dot with a solid core and a short soft edge: once stretched it becomes a line with rounded ends
    private static Texture2D CreateSoftDot()
    {
        const int size = 32;
        Texture2D texture = new(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                Vector2 point = new((x + 0.5f) / size * 2f - 1f, (y + 0.5f) / size * 2f - 1f);
                float alpha = 1f - Mathf.SmoothStep(0f, 1f, (point.magnitude - 0.6f) / 0.4f);
                texture.SetPixel(x, y, new Color(1f, 1f, 1f, alpha));
            }
        }
        texture.Apply();
        return texture;
    }
}
