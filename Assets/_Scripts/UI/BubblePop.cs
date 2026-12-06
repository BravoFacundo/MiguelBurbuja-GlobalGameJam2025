using System.Collections;
using UnityEngine;

// Bubble pop for any UI element (not only buttons), e.g. the menu container.
// Pop() grows and fades it out; it comes back to normal when its screen is shown again.
public class BubblePop : MonoBehaviour
{
    [Header("Pop")]
    [SerializeField] float popScale = 1.15f;
    [SerializeField] float popDuration = 0.15f;
    [Tooltip("Optional.")]
    [SerializeField] AudioClip popSFX;

    private CanvasGroup canvasGroup;
    private Vector3 baseScale;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();
        baseScale = transform.localScale;
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        transform.localScale = baseScale;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }

    public void Pop()
    {
        if (isActiveAndEnabled) StartCoroutine(Pop_Animation());
    }

    private IEnumerator Pop_Animation()
    {
        canvasGroup.blocksRaycasts = false;
        if (popSFX != null) SoundManager.PlaySoundAndDestroy(popSFX);

        Vector3 endScale = baseScale * popScale;
        for (float time = 0f; time < popDuration; time += Time.unscaledDeltaTime)
        {
            float t = time / popDuration;
            transform.localScale = Vector3.Lerp(baseScale, endScale, t);
            canvasGroup.alpha = 1f - t;
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}
