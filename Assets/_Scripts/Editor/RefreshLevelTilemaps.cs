using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

// One-time tool: re-applies the rule tiles on every level prefab so they only use the current tileset pieces.
// Safe to delete after running it.
public static class RefreshLevelTilemaps
{
    private const string LevelsFolder = "Assets/_Prefabs/Levels";

    [MenuItem("Miguel Burbuja/Refresh Level Tilemaps")]
    private static void Refresh()
    {
        string[] guids = AssetDatabase.FindAssets("t:Prefab", new[] { LevelsFolder });
        int tilemapCount = 0;

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            GameObject root = PrefabUtility.LoadPrefabContents(path);

            foreach (Tilemap tilemap in root.GetComponentsInChildren<Tilemap>(true))
            {
                tilemap.RefreshAllTiles();
                tilemapCount++;
            }

            PrefabUtility.SaveAsPrefabAsset(root, path);
            PrefabUtility.UnloadPrefabContents(root);
        }

        Debug.Log($"[RefreshLevelTilemaps] Refreshed {tilemapCount} tilemaps in {guids.Length} level prefabs.");
    }
}
