using System.Collections.Generic;
using System.Collections;
using UnityEngine;


public class SpawnManager : MonoBehaviour
{
    public Level level;

    public GameObject[] Level1Enemy;
    public GameObject[] Level2Enemy;
    public GameObject[] Level3Enemy;

    public MenuManager menuManager;

    public int wavesPerLevel = 3;
    public float delayBetweenWaves = 2f;
    private int currentWave = 0;
    private bool waitingForWave = false;

    public int enemyCount;
    private bool gameOver = false;
    private bool spawned = false;


    private List<GameObject> aliveEnemies = new List<GameObject>();

    void Awake()
    {
        menuManager = FindFirstObjectByType<MenuManager>();
    }
    void Update() // hcecks if the game is over or if we are waiting for the next wave
    {
        if (!spawned || gameOver|| waitingForWave) return;

        aliveEnemies.RemoveAll(e => e == null);
        enemyCount = aliveEnemies.Count;
          
       if(enemyCount ==0)
       {
            currentWave++;
            if (currentWave >= wavesPerLevel)
            {
                GameOver();
            }
            else
            {
                StartCoroutine(NextWave());
            }
       }
    }

    public void SpawnEnemies() //clears the enemies and resets the bools
    {
        StopAllCoroutines();
        foreach (GameObject e in aliveEnemies)
            if (e != null) Destroy(e);
        aliveEnemies.Clear();

        currentWave = 0;
        gameOver = false;
        waitingForWave = false;

        SpawnWave();
        spawned = true;
    }     

    IEnumerator NextWave()//makes sure there is a wait time between each wave
    {
        waitingForWave = true;
        yield return new WaitForSeconds(delayBetweenWaves);
        SpawnWave();
        waitingForWave = false;
    }

    void SpawnWave() //check which level it is and spawns the next wave if all the preious wave enemies are dead
    {
        GameObject[] entries =
            level.currentLevel == 1 ? Level1Enemy :
            level.currentLevel == 2 ? Level2Enemy :
            Level3Enemy;

           if (entries == null || entries.Length == 0) return;
           

        foreach (GameObject prefab in entries)
        {
            if (prefab == null) continue;
            aliveEnemies.Add(Instantiate(prefab));
        }
        enemyCount = aliveEnemies.Count;
        Debug.Log("Wave" + (currentWave + 1));
           
    }
    

    void GameOver() //if the game is over stops the enemies from spawning
    { 
        gameOver = true;
        Debug.Log("Waves cleared you won the game!!");

        if (level.currentLevel < 3)
            StartCoroutine(GoToNextLevel());
    }

    IEnumerator GoToNextLevel()
    {
        yield return new WaitForSeconds(delayBetweenWaves);
        menuManager.NextLevel();

    }
}
