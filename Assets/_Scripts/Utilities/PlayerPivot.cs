using UnityEngine;

// Spawn point of the player in each level. Its sprite only shows in the editor, to see where the player appears.
public class PlayerPivot : MonoBehaviour
{
    private void Awake()
    {
        Hide();
    }

    public void Hide()
    {
        foreach (SpriteRenderer sprite in GetComponentsInChildren<SpriteRenderer>(true)) sprite.enabled = false;
    }
}
