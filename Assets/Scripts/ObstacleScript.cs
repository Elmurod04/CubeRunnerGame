using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;  // bitta obstacle prefab
    public float spawnInterval = 2f;   // interval
    public float spawnRangeX = 4f;     // left-right random range
    public float offsetZ = 30f;        // spawn ahead of player

    private float timer = 0f;
    public Transform player;

    void Update()
    {
        if (player == null || obstaclePrefab == null) return; // safety check

        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }

    void SpawnObstacle()
    {
        // Random X pozitsiya
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);

        // Random Z offset biroz o‘zgartirish (player sezmasin)
        float randomZOffset = offsetZ + Random.Range(-5f, 5f); 

        Vector3 spawnPos = new Vector3(randomX, 1f, player.position.z + randomZOffset);

        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}
