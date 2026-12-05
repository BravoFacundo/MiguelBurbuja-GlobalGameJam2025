using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Wires the level buttons placed under this layout (in sibling order: first child = level 1)
// and unlocks them based on the saved progress every time the Level Selector opens.
public class LevelButtonsLayout : MonoBehaviour
{
    [Header("References")]
    [SerializeField] NavigationManager navigationManager;
    [SerializeField] GameManager gameManager;
    [SerializeField] LevelManager levelManager;

    [Header("Configuration")]
    [Tooltip("Hide buttons for levels that don't have a prefab in LevelManager yet.")]
    [SerializeField] bool hideMissingLevels = true;

    [Header("Previews")]
    [Tooltip("Filled by the menu Miguel Burbuja > Generate Level Previews.")]
    [SerializeField] List<Sprite> levelPreviews = new();
    [Tooltip("Solid color shown inside the bubble instead of the preview while the level is locked.")]
    [SerializeField] Color lockedColor = new(0.03f, 0.06f, 0.1f, 1f);

    private Button[] levelButtons;
    private Image[] levelImages;
    private Color[] baseColors; // LevelImg color set in the Inspector (keeps its transparency)

    private void Awake()
    {
        levelButtons = new Button[transform.childCount];
        levelImages = new Image[transform.childCount];
        baseColors = new Color[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            int levelNumber = i + 1;
            Transform child = transform.GetChild(i);
            Button button = child.GetComponent<Button>();
            levelButtons[i] = button;
            levelImages[i] = FindLevelImage(child);
            if (levelImages[i] != null) baseColors[i] = levelImages[i].color;
            if (button == null) continue;

            button.onClick.AddListener(() => navigationManager.Button_SelectLevel(levelNumber));
        }
    }

    private void OnEnable() => RefreshButtons();

    public void RefreshButtons()
    {
        if (levelButtons == null) return;

        int levelCount = levelManager.LevelCount;
        int unlockedLevel = Mathf.Min(GetUnlockedLevel(), levelCount);

        for (int i = 0; i < levelButtons.Length; i++)
        {
            if (levelButtons[i] == null) continue;
            int levelNumber = i + 1;
            if (hideMissingLevels) levelButtons[i].gameObject.SetActive(levelNumber <= levelCount);
            levelButtons[i].interactable = levelNumber <= unlockedLevel;
            UpdatePreview(i, levelNumber <= unlockedLevel);
        }
    }

    // LevelImg can be a direct child or inside a mask object
    private static Image FindLevelImage(Transform button)
    {
        foreach (Image image in button.GetComponentsInChildren<Image>(true))
            if (image.name == "LevelImg") return image;
        return null;
    }

    // Unlocked: the level picture inside the bubble. Locked: a solid dark color, no picture
    private void UpdatePreview(int index, bool unlocked)
    {
        Image image = levelImages[index];
        if (image == null) return;

        if (!unlocked)
        {
            image.sprite = null; // An Image without sprite draws a solid color (clipped by the mask)
            image.color = lockedColor;
            return;
        }

        Sprite preview = index < levelPreviews.Count ? levelPreviews[index] : null;
        if (preview == null) return; // Keep the button's original look
        image.sprite = preview;
        image.color = baseColors[index];
    }

    private int GetUnlockedLevel()
    {
        if (DebugManager.UnlockAllLevels) return levelButtons.Length;
        return gameManager.playerData.maxLevelReach;
    }
}
