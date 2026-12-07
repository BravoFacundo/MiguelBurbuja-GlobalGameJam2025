using System;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{

    [Header("References")]
    [SerializeField] GameManager gameManager;

    [Header("Local References")]
    public PlayerController player;
    [SerializeField] Transform playerPos;
    [SerializeField] Vector3 PlayerPool;
    [SerializeField] Transform grid;

    [Header("Levels")]    
    [SerializeField] List<GameObject> levelPrefabs;
    public int LevelCount => levelPrefabs.Count;

    private void Awake()
    {
        playerPos = player.transform;
        SendPlayerToPool();
    }
    private void OnDisable() => SendPlayerToPool();

    // Shows where the player waits off-screen (PlayerPool) while a level loads
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(PlayerPool, 0.5f);
    }

    public void SendPlayerToPool()
    {
        player.canMove = false;
        playerPos.position = PlayerPool;
    }
    private IEnumerator SendPlayerToGrid()
    {
        yield return new WaitForSeconds(1f);
        Transform playerPivot = grid.Find(grid.GetChild(0).name + "/PlayerPivot");
        playerPos.position = playerPivot.position;
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.None;
        player.GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezeRotation;
        Destroy(playerPivot.gameObject);
        player.ResetForLevel();
        player.canMove = true;
    }

    public void LoadLevel(int levelNumber)
    {
        levelNumber = Mathf.Clamp(levelNumber, 1, LevelCount);
        gameManager.playerData.currentLevel = levelNumber;
        gameManager.SaveProgress();

        int levelIndex = levelNumber - 1;
        StopAllCoroutines();
        foreach (Transform child in grid) Destroy(child.gameObject);
        GameObject level = Instantiate(levelPrefabs[levelIndex], grid);
        foreach (PlayerPivot pivot in level.GetComponentsInChildren<PlayerPivot>(true)) pivot.Hide();
        player.RefillAir();
        StartCoroutine(SendPlayerToGrid());
    }

    public void PlayerReachedGoal()
    {
        SendPlayerToPool();
        int currentLevel = gameManager.playerData.currentLevel;
        if (currentLevel == levelPrefabs.Count) gameManager.SetGameState(GameState.Win);        
        else
        {
            gameManager.playerData.currentLevel++;
            PlayerData data = gameManager.playerData;
            data.maxLevelReach = Mathf.Max(data.maxLevelReach, data.currentLevel);
            gameManager.SetGameState(GameState.Game);            
        }
    }
    public IEnumerator PlayerDie()
    {
        yield return new WaitForSeconds(.75f);
        gameManager.SetGameState(GameState.Lose);
    }

    public void JumpToLevel(int levelNumber)
    {
        SendPlayerToPool();
        gameManager.playerData.currentLevel = Mathf.Clamp(levelNumber, 1, LevelCount);
        gameManager.SetGameState(GameState.Game);
    }

}
