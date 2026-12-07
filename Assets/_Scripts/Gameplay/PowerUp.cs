using System.Collections;
using UnityEngine;

// Inhaler pickup. When grabbed it hides and comes back in the same place after respawnTime,
// so the player doesn't have to restart the level to use it again.
public class PowerUp : MonoBehaviour
{
    [Header("Respawn")]
    [Tooltip("Seconds until it appears again. 0 or less = it never comes back.")]
    [SerializeField] float respawnTime = 3f;
    [SerializeField] float appearDuration = 0.25f;

    [Header("Idle")]
    [Tooltip("Child that wobbles in place. Empty = first child with a renderer.")]
    [SerializeField] Transform visual;
    [SerializeField] float swayAngle = 8f;
    [SerializeField] float swaySpeed = 2.2f;
    [SerializeField] float breatheAmount = 0.06f;
    [SerializeField] float breatheSpeed = 3.1f;

    private Renderer[] renderers;
    private bool[] rendererStates;
    private Collider2D[] colliders;
    private Vector3 baseScale;
    private Vector3 visualScale;
    private Quaternion visualRotation;
    private float phase;

    public bool IsAvailable { get; private set; } = true;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        rendererStates = new bool[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) rendererStates[i] = renderers[i].enabled;
        colliders = GetComponentsInChildren<Collider2D>(true);
        baseScale = transform.localScale;

        if (visual == null)
        {
            foreach (Renderer rend in renderers)
                if (rend.transform != transform) { visual = rend.transform; break; }
        }
        if (visual != null)
        {
            visualScale = visual.localScale;
            visualRotation = visual.localRotation;
        }
        phase = Random.Range(0f, 10f); // so several inhalers don't move in sync
    }

    // Purely visual: rotates and breathes in place, the collider doesn't move
    private void Update()
    {
        if (visual == null || !IsAvailable) return;
        float time = Time.time + phase;
        visual.localRotation = visualRotation * Quaternion.Euler(0f, 0f, Mathf.Sin(time * swaySpeed) * swayAngle);
        visual.localScale = visualScale * (1f + Mathf.Sin(time * breatheSpeed) * breatheAmount);
    }

    public void Consume()
    {
        if (!IsAvailable) return;
        IsAvailable = false;
        SetRenderers(false);
        SetColliders(false);
        if (respawnTime > 0f) StartCoroutine(Respawn());
    }

    private IEnumerator Respawn()
    {
        yield return new WaitForSeconds(respawnTime);

        // Pops back in
        transform.localScale = Vector3.zero;
        SetRenderers(true);
        for (float time = 0f; time < appearDuration; time += Time.deltaTime)
        {
            float t = time / appearDuration;
            transform.localScale = baseScale * (1f - (1f - t) * (1f - t));
            yield return null;
        }
        transform.localScale = baseScale;

        IsAvailable = true;
        SetColliders(true);
    }

    private void SetRenderers(bool visible)
    {
        for (int i = 0; i < renderers.Length; i++) renderers[i].enabled = visible && rendererStates[i];
    }
    private void SetColliders(bool active)
    {
        foreach (Collider2D area in colliders) area.enabled = active;
    }
}
