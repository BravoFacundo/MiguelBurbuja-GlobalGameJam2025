using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Bubble pop on click, and resets the button when its screen is hidden
// (so it never comes back stuck at the hover/selected scale).
[RequireComponent(typeof(Button))]
public class BubbleButton : MonoBehaviour
{
    [Header("Pop")]
    [SerializeField] float popScale = 1.4f;
    [SerializeField] float popDuration = 0.12f;
    [Tooltip("Optional. NavigationManager already plays the button sound.")]
    [SerializeField] AudioClip popSFX;
    [Tooltip("Optional. Spawned at the button position (e.g. bubble fragments).")]
    [SerializeField] GameObject popEffectPrefab;

    private Button button;
    private Animator animator;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        button = GetComponent<Button>();
        animator = GetComponent<Animator>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = gameObject.AddComponent<CanvasGroup>();

        button.onClick.AddListener(Pop);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        transform.localScale = Vector3.one;
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        if (animator != null) animator.enabled = true;

        if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject)
            EventSystem.current.SetSelectedGameObject(null);
    }

    private void Pop()
    {
        if (isActiveAndEnabled) StartCoroutine(Pop_Animation());
    }

    private IEnumerator Pop_Animation()
    {
        if (animator != null) animator.enabled = false;
        canvasGroup.blocksRaycasts = false;

        if (popSFX != null) SoundManager.PlaySoundAndDestroy(popSFX);
        if (popEffectPrefab != null) Instantiate(popEffectPrefab, transform.position, Quaternion.identity, transform.parent);

        Vector3 startScale = transform.localScale;
        Vector3 endScale = Vector3.one * popScale;
        float time = 0f;
        while (time < popDuration)
        {
            time += Time.unscaledDeltaTime; // Works while paused
            float t = time / popDuration;
            transform.localScale = Vector3.Lerp(startScale, endScale, t);
            canvasGroup.alpha = 1f - t;
            yield return null;
        }
        canvasGroup.alpha = 0f;
    }
}
