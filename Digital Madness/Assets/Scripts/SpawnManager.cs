using System.Collections.Generic;
using UnityEngine;


public class SpawnManager : MonoBehaviour
{
    public Level level;

    public GameObject[] Level1Enemy;
    public GameObject[] Level2Enemy;
    public GameObject[] Level3Enemy;

    public int enemyCount;
    private bool gameOver = false;
    private bool spawned = false;

    private List<GameObject> aliveEnemies = new List<GameObject>();

    void Update()
    {
        if (!spawned || gameOver) return;

        aliveEnemies.RemoveAll(e => e == null);
        enemyCount = aliveEnemies.Count;
          
       if(enemyCount ==0)
       {
           GameOver();
       }
    }
    public void SpawnEnemies()
    {
        GameObject[] entries =
            level.currentLevel == 1 ? Level1Enemy :
            level.currentLevel == 2 ? Level2Enemy :
            Level3Enemy;

           if (entries == null || entries.Length == 0) return;
           

        foreach (GameObject prefab in entries)
        {
            if (prefab == null) continue;
            GameObject enemy = Instantiate(prefab);
            aliveEnemies.Add(enemy);
        }
        gameOver = false;
        spawned = true;
           
    }
    

    void GameOver()
    { 
        gameOver = true;
        Debug.Log("Waves cleared you won the game!!");
    }
}
