using System.Collections.Generic;
using UnityEngine;

// Language switch on the menu: one button per language, placed on top of each other.
// Only the current language's button shows; clicking it pops the bubble, changes the language
// (NavigationManager.Button_ToggleLanguage) and, when the screen refreshes, the other button appears.
public class LanguageToggle : MonoBehaviour
{
    [Header("Buttons")]
    [Tooltip("Same order as the languages: 0 = English, 1 = Spanish.")]
    [SerializeField] List<GameObject> languageButtons = new();

    [Header("Pop Along")]
    [Tooltip("Other bubbles that pop when switching language (e.g. the menu container). They come back in the new language.")]
    [SerializeField] List<BubblePop> popAlong = new();

    [Header("References")]
    [SerializeField] LanguageManager languageManager;
    [SerializeField] NavigationManager navigationManager;

    private void OnEnable() => Refresh();

    // Called by both language buttons (OnClick)
    public void Toggle()
    {
        foreach (BubblePop bubble in popAlong) if (bubble != null) bubble.Pop();
        navigationManager.Button_ToggleLanguage();
    }

    public void Refresh()
    {
        if (languageManager == null) return;
        for (int i = 0; i < languageButtons.Count; i++)
            if (languageButtons[i] != null) languageButtons[i].SetActive(i == languageManager.currentLanguage);
    }
}
