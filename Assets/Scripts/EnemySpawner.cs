using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private int maxEnemies = 10;
    [SerializeField] private float spawnDelay = 5f;

    [Header("Auto Spawn")]
    [SerializeField] private bool autoSpawn = true;
    [SerializeField] private bool spawnOnStart = true;

    private float nextSpawnTime = 0f;

    void Start()
    {
        if (spawnOnStart)
        {
            SpawnInitialEnemies();
        }
    }

    void Update()
    {
        if (!autoSpawn || enemyPrefab == null)
            return;

        int currentEnemyCount = FindObjectsOfType<Enemy>().Length;

        if (currentEnemyCount < maxEnemies && Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time + spawnDelay;
        }
    }

    void SpawnInitialEnemies()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("¡No hay puntos de spawn asignados en el EnemySpawner!");
            return;
        }

        int currentCount = FindObjectsOfType<Enemy>().Length;

        foreach (Transform spawnPoint in spawnPoints)
        {
            if (currentCount >= maxEnemies)
                break;

            SpawnEnemyAtPosition(spawnPoint.position, spawnPoint.rotation);
            currentCount++; 
        }
    }

    void SpawnEnemy()
    {
        if (spawnPoints == null || spawnPoints.Length == 0)
        {
            Debug.LogWarning("¡No hay puntos de spawn asignados!");
            return;
        }

        int randomIndex = Random.Range(0, spawnPoints.Length);
        Transform spawnPoint = spawnPoints[randomIndex];

        SpawnEnemyAtPosition(spawnPoint.position, spawnPoint.rotation);
    }

    void SpawnEnemyAtPosition(Vector3 position, Quaternion rotation)
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("¡No hay prefab de enemigo asignado!");
            return;
        }

        Instantiate(enemyPrefab, position, rotation);
    }

    void OnDrawGizmos()
    {
        if (spawnPoints == null)
            return;

        Gizmos.color = Color.cyan;
        foreach (Transform spawnPoint in spawnPoints)
        {
            if (spawnPoint != null)
            {
                Gizmos.DrawWireSphere(spawnPoint.position, 1f);
                Gizmos.DrawLine(spawnPoint.position, spawnPoint.position + Vector3.up * 2f);
            }
        }
    }
}