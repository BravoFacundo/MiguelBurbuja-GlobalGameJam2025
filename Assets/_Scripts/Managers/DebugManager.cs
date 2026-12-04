using UnityEngine;

// Debug overlay (top-left, toggled with F1) and debug shortcuts.
// Only active in the Editor and in Development Builds.
public class DebugManager : MonoBehaviour
{
    [Header("Overlay")]
    [SerializeField] KeyCode toggleKey = KeyCode.F1;
    [SerializeField] bool showOnStart = false;

    [Header("Levels")]
    [Tooltip("N = next level, B = previous level, R = restart level (only while playing).")]
    [SerializeField] bool levelKeys = true;
    [SerializeField] bool unlockAllLevels = false;

    [Header("References")]
    [SerializeField] GameManager gameManager;
    [SerializeField] LevelManager levelManager;
    [SerializeField] ConfigurationManager configurationManager;
    [SerializeField] LevelButtonsLayout levelButtonsLayout;

    public static bool UnlockAllLevels { get; private set; }

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    private bool showOverlay;
    private GUIStyle labelStyle;

    private void Awake()
    {
        showOverlay = showOnStart;
        UnlockAllLevels = unlockAllLevels;
    }
    private void OnValidate() => UnlockAllLevels = unlockAllLevels;

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey)) showOverlay = !showOverlay;
        Handle_LevelKeys();
    }

    //---------- LEVELS ------------------------------------------------------------------------------------------------------------------

    private void Handle_LevelKeys()
    {
        if (!levelKeys || gameManager.currentGameState != GameState.Game) return;

        int currentLevel = gameManager.playerData.currentLevel;
        if (Input.GetKeyDown(KeyCode.N)) levelManager.JumpToLevel(currentLevel + 1);
        else if (Input.GetKeyDown(KeyCode.B)) levelManager.JumpToLevel(currentLevel - 1);
        else if (Input.GetKeyDown(KeyCode.R)) levelManager.JumpToLevel(currentLevel);
    }

    private void SetUnlockAllLevels(bool value)
    {
        unlockAllLevels = value;
        UnlockAllLevels = value;
        if (levelButtonsLayout != null) levelButtonsLayout.RefreshButtons();
    }

    //---------- OVERLAY ------------------------------------------------------------------------------------------------------------------

    private void OnGUI()
    {
        labelStyle ??= new GUIStyle(GUI.skin.label) { fontSize = 14 };

        if (!showOverlay)
        {
            GUI.Label(new Rect(8, 4, 200, 24), $"{toggleKey}: Debug", labelStyle);
            return;
        }

        GUILayout.BeginArea(new Rect(8, 8, 340, 300), GUI.skin.box);
        GUILayout.Label($"DEBUG ({toggleKey} to hide)", labelStyle);

        PlayerData data = gameManager.playerData;
        GUILayout.Label($"State: {gameManager.currentGameState} | Screen: {gameManager.currentScreen} | TimeScale: {Time.timeScale}", labelStyle);
        GUILayout.Label($"Level: {data.currentLevel}/{levelManager.LevelCount} | Max reached: {data.maxLevelReach}", labelStyle);

        levelKeys = GUILayout.Toggle(levelKeys, " Level keys: N next | B previous | R restart");
        bool unlock = GUILayout.Toggle(unlockAllLevels, " Unlock all levels in Level Selector");
        if (unlock != unlockAllLevels) SetUnlockAllLevels(unlock);

        if (GUILayout.Button("Reset progress"))
        {
            gameManager.ResetProgress();
            if (levelButtonsLayout != null) levelButtonsLayout.RefreshButtons();
        }

        if (configurationManager != null)
        {
            GUILayout.Label($"Mic: {(configurationManager.micEnabled ? "ON" : "OFF")} | Volume: {configurationManager.CurrentVolume:0.000} | Threshold: {configurationManager.threshold:0.000}", labelStyle);
            GUILayout.Label(configurationManager.IsAboveThreshold ? "Mic: BLOWING" : "Mic: silent", labelStyle);
        }

        GUILayout.EndArea();
    }
#endif
}
