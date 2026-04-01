// EnemySpawner.cs
// Attach to an empty "EnemySpawner" GameObject.
//
// INTENTIONAL BUG B:
// Enemies begin spawning as soon as the scene loads — even while
// the Main Menu canvas is visible. No game state check is performed.
// Students must fix this by checking a GameManager state in SpawnEnemy().

using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject enemyPrefab;
    public float      spawnInterval  = 3f;   // seconds between spawns
    public float      spawnRadius    = 10f;  // world-space distance from centre

    private float spawnTimer;

    private void Start()
    {
        spawnTimer = spawnInterval; // spawn first enemy quickly at start

        // -------------------------------------------------------
        // BUG B:
        // We spawn one enemy immediately when the scene loads,
        // which happens before the player has pressed "Start Game".
        // -------------------------------------------------------
        SpawnEnemy();
        Debug.Log("EnemySpawner: Enemy spawned on scene load!");
    }

    private void Update()
    {
        // -------------------------------------------------------
        // BUG B:
        // The timer runs regardless of game state. Enemies keep
        // spawning during the Main Menu and the Pause screen.
        // -------------------------------------------------------
        spawnTimer -= Time.deltaTime;
        if (spawnTimer <= 0f)
        {
            SpawnEnemy();
            spawnTimer = spawnInterval;
        }
    }

    private void SpawnEnemy()
    {
        if (enemyPrefab == null)
        {
            Debug.LogWarning("EnemySpawner: enemyPrefab is not assigned!");
            return;
        }

        // Pick a random point on a circle around the origin
        Vector2 randomDir      = Random.insideUnitCircle.normalized;
        Vector3 spawnPosition  = new Vector3(randomDir.x, randomDir.y, 0f) * spawnRadius;

        Instantiate(enemyPrefab, spawnPosition, Quaternion.identity);
    }
}
