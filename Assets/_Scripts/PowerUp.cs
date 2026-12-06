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

    private Renderer[] renderers;
    private bool[] rendererStates;
    private Collider2D[] colliders;
    private Vector3 baseScale;

    public bool IsAvailable { get; private set; } = true;

    private void Awake()
    {
        renderers = GetComponentsInChildren<Renderer>(true);
        rendererStates = new bool[renderers.Length];
        for (int i = 0; i < renderers.Length; i++) rendererStates[i] = renderers[i].enabled;
        colliders = GetComponentsInChildren<Collider2D>(true);
        baseScale = transform.localScale;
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
