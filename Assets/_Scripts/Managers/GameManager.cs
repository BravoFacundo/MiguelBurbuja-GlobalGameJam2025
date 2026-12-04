using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Game, Lose, Win, Language }

public class GameManager : MonoBehaviour
{

    [Header("Navigation")]
    public GameState currentGameState;
    public string currentScreen;
    public int currentLevel;

    [Header("Player Data")]
    public PlayerData playerData;

    [Header("Local References")]
    [SerializeField] NavigationManager navigationManager;
    [SerializeField] HUDManager uiManager;
    [SerializeField] MusicManager soundManager;

    [Header("References")]
    [SerializeField] LevelManager levelManager;

    private const string SaveKey = "PlayerData";

    private void Awake() => playerData = LoadProgress();
    private void Start() => SetGameState(currentGameState);

    //---------- GAME STATES ------------------------------------------------------------------------------------------------------------------

    public void SetGameState(GameState gameState)
    {
        currentGameState = gameState;
        Time.timeScale = 1f;
        currentLevel = playerData.currentLevel;

        switch (gameState)
        {
            case GameState.Menu:
                levelManager.gameObject.SetActive(false);
                navigationManager.ActivateScreen("Menu");
                if (playerData.currentLevel != 1) navigationManager.HasPreviousProgress();
                soundManager.SetMusicTrack("Menu");
                soundManager.DisableTenseTrack();
                break;

            case GameState.Game:
                levelManager.gameObject.SetActive(true);
                levelManager.LoadLevel(playerData.currentLevel);
                navigationManager.ActivateScreen("Game");
                soundManager.SetMusicTrack("Game");
                break;

            case GameState.Lose:
                navigationManager.ActivateScreen("Lose");
                break;
            case GameState.Win:
                navigationManager.ActivateScreen("Win");
                break;

            case GameState.Language:
                navigationManager.ActivateScreen("Language");
                currentScreen = "Menu";
                break;
        }        
    }

    public IEnumerator ExitGame()
    {
        SaveProgress();
        Debug.Log("Exiting Game... Saving Progress");
        yield return new WaitForSeconds(.5f);
        Application.Quit();
    }

    //---------- SAVE DATA ------------------------------------------------------------------------------------------------------------------

    // PlayerPrefs works on every platform (IndexedDB on WebGL), unlike File IO.
    public void SaveProgress()
    {
        PlayerPrefs.SetString(SaveKey, JsonUtility.ToJson(playerData));
        PlayerPrefs.Save();
    }

    private PlayerData LoadProgress()
    {
        string json = PlayerPrefs.GetString(SaveKey, string.Empty);
        if (string.IsNullOrWhiteSpace(json)) return CreateDefaultData();

        try
        {
            PlayerData data = JsonUtility.FromJson<PlayerData>(json);
            if (data != null) return data;
        }
        catch (System.Exception ex)
        {
            Debug.LogWarning($"Failed to parse saved data: {ex.Message}");
        }
        return CreateDefaultData();
    }

    private PlayerData CreateDefaultData() => new() { currentLevel = 1, maxLevelReach = 1 };

    [ContextMenu("Reset Progress")]
    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(SaveKey);
        playerData = CreateDefaultData();
        Debug.Log("Progress reset.");
    }

}
