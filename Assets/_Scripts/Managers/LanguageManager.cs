using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.IO;

public class LanguageManager : MonoBehaviour
{
    [Header("Configuration")]
    public int currentLanguage = 0;
    [SerializeField] bool generateCSV = false;

    [Header("CSV")]
    public TextAsset csvFile;
    public string csvFileName = "localization";

    [Header("References")]
    public List<TextMeshProUGUI> texts;
    public Dictionary<string, string[]> translations = new();

    private const string LanguageKey = "Language";
    public static int Current { get; private set; }
    public static event System.Action<int> LanguageChanged; // For localized images (e.g. the game logo)
    public int LanguageCount => 2; // English, Spanish (CSV columns)

    private void Awake()
    {
        LoadCSV();
        currentLanguage = PlayerPrefs.GetInt(LanguageKey, currentLanguage);
        Current = currentLanguage;
    }

    public void SetLanguage(int languageID)
    {
        currentLanguage = languageID;
        PlayerPrefs.SetInt(LanguageKey, languageID); // Remember it for the next session
        PlayerPrefs.Save();
        Current = languageID;
        LanguageChanged?.Invoke(languageID);

        foreach (var text in texts)
        {
            string key = text.transform.parent != null ? text.transform.parent.name : text.gameObject.name;

            if (translations.ContainsKey(key))
                text.text = translations[key][currentLanguage];
        }
    }

    //---------- CSV ------------------------------------------------------------------------------------------------------------------

    private void LoadCSV()
    {
        TextAsset csvFile = Resources.Load<TextAsset>(csvFileName);
        if (csvFile == null)
        {
            Debug.LogError($"CSV File not found in: {csvFileName}.csv");
            return;
        }

        string[] lines = csvFile.text.Split('\n');

        for (int i = 1; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrWhiteSpace(line)) continue;

            string[] columns = line.Split(',');

            if (columns.Length < 3)
            {
                Debug.LogWarning($"Skipping malformed CSV line: {line}");
                continue;
            }

            string key = columns[0].Trim();
            string englishText = columns[1].Trim();
            string spanishText = columns[2].Trim();

            translations[key] = new string[] { englishText, spanishText };
        }
    }
    private void Start()
    {
#if UNITY_EDITOR
        if (generateCSV) GenerateCSV(); // Before applying a language, so the CSV gets the original texts
#endif
        SetLanguage(currentLanguage); // Apply the saved language to all texts
    }

#if UNITY_EDITOR
    public void GenerateCSV()
    {
        string filePath = Path.Combine(Application.dataPath, "Resources", csvFileName + ".csv");

        List<string> lines = new() { "Key,English,Spanish" };

        foreach (var text in texts)
        {
            string key = text.transform.parent != null ? text.transform.parent.name : text.gameObject.name;
            string englishText = text.text;
            lines.Add($"{key},{englishText},");
        }

        File.WriteAllLines(filePath, lines);
        Debug.Log($"CSV generado en: {filePath}");
        UnityEditor.AssetDatabase.Refresh();
    }
#endif
}
