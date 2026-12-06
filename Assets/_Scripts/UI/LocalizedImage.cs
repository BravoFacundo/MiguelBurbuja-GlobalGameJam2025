using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

// Image with one sprite per language (e.g. the game logo). Same order as the languages: 0 = English, 1 = Spanish.
[RequireComponent(typeof(Image))]
public class LocalizedImage : MonoBehaviour
{
    [Header("Sprites")]
    [SerializeField] List<Sprite> languageSprites = new();

    private Image image;

    private void Awake() => image = GetComponent<Image>();

    private void OnEnable()
    {
        LanguageManager.LanguageChanged += Apply;
        Apply(LanguageManager.Current);
    }
    private void OnDisable() => LanguageManager.LanguageChanged -= Apply;

    private void Apply(int language)
    {
        if (language >= 0 && language < languageSprites.Count && languageSprites[language] != null)
            image.sprite = languageSprites[language];
    }
}
