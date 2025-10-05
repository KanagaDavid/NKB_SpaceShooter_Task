using UnityEngine;

public class GameManager : MonoBehaviour
{
    public float spawnRate = 2f;
    public float spawnOffset = 9f;
    public float spawnY = 5f;

    void Start()
    {
        InvokeRepeating(nameof(SpawnAsteroid), 1f, spawnRate);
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
}