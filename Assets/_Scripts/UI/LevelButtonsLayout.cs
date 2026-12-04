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

    private Button[] levelButtons;

    private void Awake()
    {
        levelButtons = new Button[transform.childCount];
        for (int i = 0; i < transform.childCount; i++)
        {
            int levelNumber = i + 1;
            Button button = transform.GetChild(i).GetComponent<Button>();
            levelButtons[i] = button;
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
        }
    }

    private int GetUnlockedLevel()
    {
        if (DebugManager.UnlockAllLevels) return levelButtons.Length;
        return gameManager.playerData.maxLevelReach;
    }
}
