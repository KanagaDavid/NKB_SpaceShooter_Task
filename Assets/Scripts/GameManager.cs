using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public float spawnRate = 2f;
    public float spawnOffset = 9f;
    public float spawnY = 5f;
    public GameObject gameOverPanel;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnRate);
        InvokeRepeating(nameof(SpawnEnemy), 15f, 15f);
    }

    void SpawnAsteroid()
    {
        int side = Random.Range(0, 4);
        Vector2 spawnPos = Vector2.zero;

        switch (side)
        {
            case 0: // Left
                spawnPos = new Vector2(-spawnOffset, Random.Range(-spawnY, spawnY));
                break;
            case 1: // Right
                spawnPos = new Vector2(spawnOffset, Random.Range(-spawnY, spawnY));
                break;
            case 2: // Top
                spawnPos = new Vector2(Random.Range(-spawnOffset, spawnOffset), spawnY + 1f);
                break;
            case 3: // Bottom
                spawnPos = new Vector2(Random.Range(-spawnOffset, spawnOffset), -spawnY - 1f);
                break;
        }

        GameObject asteroid = ObjectPool.Instance.SpawnFromPool("Asteroid", spawnPos, Quaternion.identity);
        Vector2 directionToCenter = (-spawnPos).normalized;
        asteroid.GetComponent<Asteroid>().Initialize(directionToCenter);
    }

    void SpawnEnemy()
    {
        int side = Random.Range(0, 2);
        Vector2 spawnPos = Vector2.zero;

        switch (side)
        {
            case 0: // Left
                spawnPos = new Vector2(-spawnOffset, Random.Range(-spawnY, spawnY));
                break;
            case 1: // Right
                spawnPos = new Vector2(spawnOffset, Random.Range(-spawnY, spawnY));
                break;
        }

        GameObject asteroid = ObjectPool.Instance.SpawnFromPool("Enemy", spawnPos, Quaternion.identity);
        Vector2 directionToCenter = (-spawnPos).normalized;
        asteroid.GetComponent<Enemy>().Initialize(directionToCenter);
    }

    public void GameOver()
    {
        gameOverPanel.SetActive(true);
    }

    public void RestartBttn()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}