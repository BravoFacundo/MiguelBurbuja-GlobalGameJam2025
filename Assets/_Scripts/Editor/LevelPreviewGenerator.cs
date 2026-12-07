using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;

// Miguel Burbuja > Generate Level Previews
// Renders every level of LevelManager with the Main Camera, saves the pictures in Art/Sprites/LevelPreviews
// and assigns them to the Level Selector. Run it again after changing a level, then save the scene.
public static class LevelPreviewGenerator
{
    private const string Folder = "Assets/Art/Sprites/LevelPreviews";
    private const int Width = 474;   // Same aspect as the button's LevelImg (237 x 156)
    private const int Height = 312;
    private const float GameAspect = 16f / 9f;

    [MenuItem("Miguel Burbuja/Generate Level Previews")]
    private static void Generate()
    {
        LevelManager levelManager = Object.FindFirstObjectByType<LevelManager>(FindObjectsInactive.Include);
        LevelButtonsLayout layout = Object.FindFirstObjectByType<LevelButtonsLayout>(FindObjectsInactive.Include);
        Camera camera = Camera.main;
        if (levelManager == null || layout == null || camera == null)
        {
            Debug.LogError("[LevelPreviews] Open the Game scene first (needs LevelManager, LevelButtonsLayout and the Main Camera).");
            return;
        }

        SerializedObject levelData = new(levelManager);
        Transform grid = (Transform)levelData.FindProperty("grid").objectReferenceValue;
        SerializedProperty prefabs = levelData.FindProperty("levelPrefabs");
        Directory.CreateDirectory(Folder);

        // Hide what shouldn't be in the picture: levels already placed in the grid and the player
        List<GameObject> hidden = new();
        foreach (Transform child in grid) Hide(child.gameObject, hidden);
        if (levelManager.player != null) Hide(levelManager.player.gameObject, hidden);

        RenderTexture renderTexture = new(Width, Height, 24);
        Texture2D picture = new(Width, Height, TextureFormat.RGB24, false);
        RenderTexture previousTarget = camera.targetTexture;
        float previousSize = camera.orthographicSize;
        List<Sprite> previews = new();

        try
        {
            // Keep the whole width the player sees in game, even if the picture is less wide
            camera.orthographicSize = previousSize * GameAspect / ((float)Width / Height);
            camera.targetTexture = renderTexture;

            for (int i = 0; i < prefabs.arraySize; i++)
            {
                GameObject prefab = (GameObject)prefabs.GetArrayElementAtIndex(i).objectReferenceValue;
                if (prefab == null) { previews.Add(null); continue; }

                GameObject level = Object.Instantiate(prefab, grid);
                foreach (PlayerPivot pivot in level.GetComponentsInChildren<PlayerPivot>(true))
                    foreach (SpriteRenderer sprite in pivot.GetComponentsInChildren<SpriteRenderer>(true)) sprite.enabled = false;

                camera.Render();
                RenderTexture.active = renderTexture;
                picture.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                picture.Apply();
                RenderTexture.active = null;
                Object.DestroyImmediate(level);

                previews.Add(SavePreview(picture, $"{Folder}/LevelPreview_{i + 1:00}.png"));
            }
        }
        finally
        {
            camera.targetTexture = previousTarget;
            camera.orthographicSize = previousSize;
            foreach (GameObject go in hidden) go.SetActive(true);
            Object.DestroyImmediate(renderTexture);
            Object.DestroyImmediate(picture);
        }

        // Assign them to the Level Selector
        SerializedObject layoutData = new(layout);
        SerializedProperty list = layoutData.FindProperty("levelPreviews");
        list.arraySize = previews.Count;
        for (int i = 0; i < previews.Count; i++) list.GetArrayElementAtIndex(i).objectReferenceValue = previews[i];
        layoutData.ApplyModifiedProperties();

        Debug.Log($"[LevelPreviews] {previews.Count} previews saved in {Folder} and assigned to the Level Selector. Save the scene.");
    }

    private static void Hide(GameObject target, List<GameObject> hidden)
    {
        if (!target.activeSelf) return;
        target.SetActive(false);
        hidden.Add(target);
    }

    private static Sprite SavePreview(Texture2D picture, string path)
    {
        File.WriteAllBytes(path, picture.EncodeToPNG());
        AssetDatabase.ImportAsset(path);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();

        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}
