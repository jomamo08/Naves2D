using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; 

public class GameManagerScript : MonoBehaviour
{
    public GameObject EnemyPrefab;
    public TMP_Text gameOverText;
    public TMP_Text restartText;
    public bool IsGameOver = false;

    public float spawnRate = 2.0f;
    public float minSpawnRate = 0.5f;
    public float difficultyStep = 0.1f;
    private float nextSpawnTime = 0.0f;

    void Start()
    {
        Time.timeScale = 1;
        
        if (gameOverText != null)
        {
            gameOverText.text = "";
        }
        
        if (restartText != null)
        {
            restartText.text = "";
        }
    }

    void Update()
    {
        if (IsGameOver)
        {
            if (Input.GetKeyDown(KeyCode.R))
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
            return;
        }

        if (Time.time > nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnRate;
            
            if (spawnRate > minSpawnRate)
            {
                spawnRate -= difficultyStep;
            }
        }
    }

    void SpawnEnemy()
    {
        if (EnemyPrefab == null) return;

        GameObject enemy = Instantiate(EnemyPrefab);
        
        EnemyScript enemyScript = enemy.GetComponent<EnemyScript>();
        
        if (enemyScript != null)
        {
            enemyScript.gameManager = this;
        }
    }

    public void SetGameOver()
    {
        if (gameOverText != null)
        {
            gameOverText.gameObject.SetActive(true);
            gameOverText.text = "GAME OVER";
        }
        
        if (restartText != null)
        {
            restartText.gameObject.SetActive(true);
            restartText.text = "Press R to Restart";
        }

        IsGameOver = true;
        Time.timeScale = 0;
    }
}