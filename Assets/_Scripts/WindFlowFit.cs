using UnityEngine;

// Keeps the wind Flow visual exactly on the Area's BoxCollider2D (size and offset),
// in the editor and in game, so the drawn wind always matches the hitbox you define.
[ExecuteAlways]
public class WindFlowFit : MonoBehaviour
{
    [Header("References")]
    [SerializeField] BoxCollider2D area;

    private void Start() => Fit();

#if UNITY_EDITOR
    private void Update()
    {
        if (!Application.isPlaying) Fit(); // Follow the collider while editing levels
    }
#endif

    private void Fit()
    {
        if (area == null) area = GetComponentInParent<BoxCollider2D>();
        if (area == null) return;

        Vector3 position = new(area.offset.x, area.offset.y, 0f);
        Vector3 scale = new(area.size.x, area.size.y, 1f);
        if (transform.localPosition != position) transform.localPosition = position;
        if (transform.localScale != scale) transform.localScale = scale;
    }
}
