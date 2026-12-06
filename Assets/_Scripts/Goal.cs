using System;
using System.Collections;
using UnityEngine;

// Level goal (a hole). The player has to stay inside the area for holdTime seconds:
// the hole grows from small to medium while charging and shrinks back if the player leaves.
// Once charged it opens to full size and absorbs the player.
public class Goal : MonoBehaviour
{
    [Header("Hold")]
    [Tooltip("Seconds the player has to stay inside. 0 = finish on touch.")]
    [SerializeField] float holdTime = 1.5f;
    [Tooltip("How fast the charge drops after leaving, relative to the charge speed.")]
    [SerializeField] float drainMultiplier = 1.5f;

    [Header("Hole Size (x original scale)")]
    [SerializeField] float startSize = 0.6f;
    [SerializeField] float chargedSize = 1f;
    [SerializeField] float openSize = 1.6f;

    [Header("Absorb Animation")]
    [SerializeField] float openDuration = 0.15f;
    [SerializeField] float absorbDuration = 0.8f;
    [Tooltip("Turns around the hole before falling in.")]
    [SerializeField] float spiralTurns = 1.5f;
    [Tooltip("Vertical squash of the spiral (1 = circle, lower = flatter ellipse).")]
    [SerializeField] float ellipseRatio = 0.5f;
    [Tooltip("How high the spiral rises before dropping into the hole.")]
    [SerializeField] float liftHeight = 1f;
    [Tooltip("Spiral radius used when the player is already at the center.")]
    [SerializeField] float minSpiralRadius = 0.75f;
    [SerializeField] AudioClip suctionSFX;
    [Tooltip("Played when the player is fully inside (positive, opposite to the death pop).")]
    [SerializeField] AudioClip completeSFX;

    [Header("Charge Sound")]
    [Tooltip("Loop that grows while the player stays inside: louder and higher with the charge.")]
    [SerializeField] AudioClip chargeLoop;
    [Range(0f, 1f)] [SerializeField] float chargeMaxVolume = 0.6f;
    [SerializeField] float chargeMinPitch = 0.8f;
    [SerializeField] float chargeMaxPitch = 1.8f;

    [Header("Local References")]
    [SerializeField] Transform holeVisual;

    private AudioSource chargeSource;

    private Vector3 holeBaseScale;
    private PlayerController playerInside;
    private float charge;
    private bool completed;

    public float Charge => charge;

    private void Awake()
    {
        holeBaseScale = holeVisual.localScale;
        SetHoleSize(startSize);

        chargeSource = gameObject.AddComponent<AudioSource>();
        chargeSource.clip = chargeLoop;
        chargeSource.loop = true;
        chargeSource.playOnAwake = false;
        chargeSource.volume = 0f;
    }

    private void Start() => chargeSource.outputAudioMixerGroup = SoundManager.SfxGroup;

    private void Update()
    {
        if (completed) return;

        bool charging = playerInside != null && !playerInside.LevelEnded;
        if (charging) charge = holdTime > 0f ? charge + Time.deltaTime / holdTime : 1f;
        else charge -= Time.deltaTime * drainMultiplier / Mathf.Max(holdTime, 0.01f);
        charge = Mathf.Clamp01(charge);

        SetHoleSize(Mathf.Lerp(startSize, chargedSize, charge));
        UpdateChargeSound();

        if (charging && charge >= 1f) StartCoroutine(Absorb(playerInside));
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        PlayerController player = other.GetComponentInParent<PlayerController>();
        if (player != null) playerInside = player;
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (playerInside != null && other.GetComponentInParent<PlayerController>() == playerInside) playerInside = null;
    }

    //---------- ABSORB ------------------------------------------------------------------------------------------------------------------

    private IEnumerator Absorb(PlayerController player)
    {
        completed = true;
        chargeSource.Stop();
        player.StartGoalAbsorb();
        if (suctionSFX != null) SoundManager.PlaySoundAndDestroy(suctionSFX);

        // The hole opens at once
        yield return Animate(openDuration, t => SetHoleSize(Mathf.Lerp(chargedSize, openSize, EaseOut(t))));

        // From wherever it is, the player spirals up around the hole (spring-like path) and drops in
        Transform playerTransform = player.transform;
        SpriteRenderer playerSprite = player.SpriteRenderer;
        Vector3 center = transform.position;
        Vector3 startPos = playerTransform.position;
        Vector2 offset = startPos - center;
        float startRadius = Mathf.Max(offset.magnitude, minSpiralRadius);
        float startAngle = offset.sqrMagnitude > 0.0001f ? Mathf.Atan2(offset.y, offset.x) : Mathf.PI * 0.5f;
        Vector3 startScale = playerTransform.localScale;
        Color startColor = playerSprite.color;

        yield return Animate(absorbDuration, t =>
        {
            float angle = startAngle + spiralTurns * 2f * Mathf.PI * t;
            float radius = startRadius * (1f - t * t);         // Tightens faster at the end
            float lift = liftHeight * Mathf.Sin(Mathf.PI * t); // Rises, then comes back down into the hole
            Vector3 spiralPos = center + new Vector3(Mathf.Cos(angle) * radius, Mathf.Sin(angle) * radius * ellipseRatio + lift, 0f);
            spiralPos.z = startPos.z;

            // Blend in from the real start position so there is no jump
            playerTransform.position = Vector3.Lerp(startPos, spiralPos, Mathf.SmoothStep(0f, 1f, t / 0.15f));

            float fall = Mathf.SmoothStep(0f, 1f, (t - 0.5f) / 0.5f); // Shrinks and fades in the second half
            playerTransform.localScale = Vector3.Lerp(startScale, Vector3.zero, fall);
            playerSprite.color = new Color(startColor.r, startColor.g, startColor.b, 1f - fall);
        });

        if (completeSFX != null) SoundManager.PlaySoundAndDestroy(completeSFX);
        player.FinishGoal();
    }

    private IEnumerator Animate(float duration, Action<float> step)
    {
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            step(time / duration);
            yield return null;
        }
        step(1f);
    }

    // Grows with the charge: silent when empty, louder and higher pitched as it fills
    private void UpdateChargeSound()
    {
        if (chargeLoop == null) return;
        chargeSource.volume = charge * chargeMaxVolume;
        chargeSource.pitch = Mathf.Lerp(chargeMinPitch, chargeMaxPitch, charge);

        if (charge > 0f && !chargeSource.isPlaying) chargeSource.Play();
        else if (charge <= 0f && chargeSource.isPlaying) chargeSource.Stop();
    }

    private static float EaseOut(float t) => 1f - (1f - t) * (1f - t);
    private void SetHoleSize(float size) => holeVisual.localScale = holeBaseScale * size;
}
