using System.Collections;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class NavigationManager : MonoBehaviour
{
    Canvas canvas;
    Dictionary<string, GameObject> screenD = new();

    [Header("Configuration")]
    [SerializeField] float pressDelay = 1f;

    [Header("Sounds")]
    [SerializeField] AudioClip buttonSFX;
    [SerializeField] AudioClip exitSFX;

    [Header("Platform")]
    [Tooltip("Hidden on WebGL, where Application.Quit does nothing.")]
    [SerializeField] GameObject exitButton;

    [Header("References")]
    [SerializeField] TMP_Text playButtonText;
    [SerializeField] TMP_Text TutorialButtonText;
    
    GameManager gameManager;
    LanguageManager languageManager;

    void Awake()
    {
        gameManager = transform.parent.GetComponentInChildren<GameManager>();
        languageManager = transform.parent.GetComponentInChildren<LanguageManager>();
        canvas = GameObject.FindGameObjectWithTag("Canvas").GetComponent<Canvas>();
        
        GetScreens(canvas);
        foreach (Transform screen in canvas.transform) screen.gameObject.SetActive(false);

        if (exitButton != null) exitButton.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
    }

    private void Update() => Handle_Inputs();

    //---------- INPUTS ------------------------------------------------------------------------------------------------------------------

    private void Handle_Inputs()
    {
        if (Input.anyKeyDown)
        {
            bool menuPressed = Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P);
            if (gameManager.currentGameState == GameState.Menu) return;

            if (menuPressed) Delayed_Action(GameState.Menu, exitSFX);                                     // Esc / P: back to menu, also from Lose
            else if (gameManager.currentGameState == GameState.Lose) Delayed_Action(GameState.Game, buttonSFX); // Any other key: retry
        }
    }

    //---------- SCREENS ------------------------------------------------------------------------------------------------------------------

    private void GetScreens(Canvas canvas)
    {
        foreach (Transform child in canvas.transform)
        {
            GameObject screen = child.gameObject;
            string[] parts = screen.name.Split('_');
            if (parts.Length == 2)
            {
                string id = parts[0];
                string name = parts[1];

                if (!screenD.ContainsKey(id)) screenD.Add(id, screen);
                if (!screenD.ContainsKey(name)) screenD.Add(name, screen);
            }
        }
    }

    public void ActivateScreen(object screenIdentifier)
    {
        foreach (GameObject screen in screenD.Values) screen.SetActive(false);

        string key = screenIdentifier is int index ? index.ToString() : screenIdentifier.ToString();
        if (screenD.ContainsKey(key))
        {
            screenD[key].SetActive(true);
            string[] parts = screenD[key].name.Split('_'); //Debug.Log(parts[1]);
            gameManager.currentScreen = parts[1];
        }
        else Debug.LogError($"Pantalla no encontrada: {screenIdentifier}");
    }

    //---------- ACTIONS ------------------------------------------------------------------------------------------------------------------

    private void Delayed_Action(object target, AudioClip sfx)
        => StartCoroutine(Delayed_Action(target, pressDelay, sfx));
    private IEnumerator Delayed_Action(object target, float delay, AudioClip sfx)
    {
        SoundManager.PlaySoundAndDestroy(sfx);
        yield return new WaitForSecondsRealtime(delay);

        if (target is System.Action action) action();
        else if (target is GameState gameState) gameManager.SetGameState(gameState);
        else if (target is int index) ActivateScreen(index.ToString());
        else if (target is string str)
        {
            if (int.TryParse(str, out int numIndex)) ActivateScreen(numIndex.ToString());
            else ActivateScreen(str);
        }
        else Debug.LogError($"Tipo de parámetro no válido en Delayed_Action: {target}");
    }

    //---------- BUTTONS ------------------------------------------------------------------------------------------------------------------

    public void Button_Play()
    {
        UpdateLoreButtonText();
        Delayed_Action("Lore", buttonSFX);
    }
    public void Button_LevelSelector() => Delayed_Action("LevelSelector", buttonSFX);
    public void Button_Configuration() => Delayed_Action("Configuration", buttonSFX);
    public void Button_Credits() => Delayed_Action("Credits", buttonSFX);
    public void Button_Retry() => Delayed_Action(GameState.Game, buttonSFX);
    public void Button_Continue() => Delayed_Action(GameState.Game, buttonSFX);
    public void Button_Next()
    {
        if(gameManager.currentScreen == "Lore")
        {
            if (gameManager.playerData.maxLevelReach <= 1)
            {
                Delayed_Action("Tutorial", buttonSFX);
                return;
            }
        }
        Delayed_Action(GameState.Game, buttonSFX);
    }
    public void Button_Back()
    {
        if (gameManager.currentScreen == "Tutorial") Delayed_Action("Lore", buttonSFX);
        else Delayed_Action("Menu", buttonSFX);
    }    
    public void Button_SelectLevel(int levelNumber)
    {
        gameManager.playerData.currentLevel = levelNumber;
        Delayed_Action(GameState.Game, buttonSFX);
    }
    public void Button_Exit() => StartCoroutine(gameManager.ExitGame());

    // The language changes after the delay, while the screen refreshes, so it pops out in one language and comes back in the other
    public void Button_LanguageSelection(int languageID)
    {
        string screen = gameManager.currentScreen;
        Delayed_Action((System.Action)(() =>
        {
            languageManager.SetLanguage(languageID);
            ActivateScreen(screen);
        }), buttonSFX);
    }
    // Menu language switch: both buttons call this, it goes to the next language
    public void Button_ToggleLanguage()
    {
        int nextLanguage = (languageManager.currentLanguage + 1) % languageManager.LanguageCount;
        Button_LanguageSelection(nextLanguage);
    }
    public void HasPreviousProgress()
    {
        if (languageManager.currentLanguage == 0)
        {
            playButtonText.text = "Continue";
        }
        else
        {
            playButtonText.text = "Continuar";
        }
    }
    // The lore button opens the tutorial only on the first playthrough, so its text says where it goes
    private void UpdateLoreButtonText()
    {
        bool firstTime = gameManager.playerData.maxLevelReach <= 1;
        bool english = languageManager.currentLanguage == 0;
        if (firstTime) TutorialButtonText.text = "Tutorial";
        else TutorialButtonText.text = english ? "Play" : "Jugar";
    }

}
