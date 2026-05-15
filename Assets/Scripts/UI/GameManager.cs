using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("Player Spawn")]
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    public bool spawnPlayerOnStart = true;

    private GameObject playerInstance;
    private Transform playerTransform;

    [Header("Wave Setup")]
    public GameObject enemyPrefab;
    public Transform[] spawnPoints;

    public float timeBetweenWaves = 3f;
    public int startEnemies = 1;
    public int enemiesIncreasePerWave = 1;
    public int maxWaves = 6;

    [Header("Procedural Spawn Settings")]
    public bool useProceduralSpawns = true;
    public Transform arenaCenter;
    public float spawnRadius = 25f;
    public float minDistanceFromPlayer = 10f;
    public float minDistanceBetweenEnemies = 3f;
    public int spawnAttempts = 30;

    [Header("Runtime")]
    public int currentWave = 0;
    public int score = 0;

    private int enemiesAlive = 0;
    private bool waveInProgress = false;
    private bool roundEnded = false;
    private float nextWaveTime = 0f;

    [Header("Round Setup")]
    public VictoryUI victoryUI;
    public string levelId = "Level1";

    [Header("Boss Setup")]
    public GameObject bossPrefab;
    public int bossWave = 6;
    public Transform bossSpawnPoint;

    private UIManager ui;

    void Start()
    {
        Time.timeScale = 1f;
        roundEnded = false;

        ScoreSystem.SetCurrentLevel(levelId);

        if (victoryUI == null)
            victoryUI = FindFirstObjectByType<VictoryUI>();

        ui = FindFirstObjectByType<UIManager>();
        ui?.SetWave(currentWave);
        ui?.SetScore(score);

        if (spawnPlayerOnStart)
            SpawnPlayer();

        nextWaveTime = Time.time + 1f;
    }

    void Update()
    {
        if (roundEnded) return;
        if (playerTransform == null) return;

        if (!waveInProgress && currentWave < maxWaves && Time.time >= nextWaveTime)
        {
            StartNextWave();
        }
    }

    public void SpawnPlayer()
    {
        if (playerPrefab == null || playerSpawnPoint == null)
        {
            Debug.LogError("GameManager: Player prefab or spawn point missing!");
            return;
        }

        if (playerInstance != null)
            Destroy(playerInstance);

        Vector3 spawnPos = GetSpawnPositionOnNavMesh(playerSpawnPoint.position, 5f);
        playerInstance = Instantiate(playerPrefab, spawnPos, playerSpawnPoint.rotation);
        playerTransform = playerInstance.transform;

        var agent = playerInstance.GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
            agent.Warp(spawnPos);

        var camFollow = FindFirstObjectByType<CameraFollow>();
        if (camFollow != null)
            camFollow.target = playerTransform;
    }

    void StartNextWave()
    {
        if (roundEnded) return;

        if (enemyPrefab == null)
        {
            Debug.LogError("GameManager: Enemy Prefab is not assigned!");
            return;
        }

        if (!useProceduralSpawns && (spawnPoints == null || spawnPoints.Length == 0))
        {
            Debug.LogError("GameManager: No spawn points assigned and procedural spawns are disabled!");
            return;
        }

        currentWave++;
        ui?.SetWave(currentWave);

        bool isBossWave = currentWave == bossWave && bossPrefab != null;
        int enemyCount = isBossWave ? 1 : startEnemies + (currentWave - 1) * enemiesIncreasePerWave;

        enemiesAlive = enemyCount;
        waveInProgress = true;

        List<Vector3> usedSpawnPositions = new List<Vector3>();

        for (int i = 0; i < enemyCount; i++)
        {
            GameObject prefabToSpawn = isBossWave ? bossPrefab : enemyPrefab;
            Quaternion spawnRotation = Quaternion.identity;
            Vector3 spawnPos;

            if (isBossWave)
            {
                Transform bossSpawn = bossSpawnPoint != null ? bossSpawnPoint : arenaCenter;

                if (bossSpawn == null)
                {
                    Debug.LogError("GameManager: Boss spawn point and arena center are both missing!");
                    return;
                }

                spawnPos = GetSpawnPositionOnNavMesh(bossSpawn.position, 10f);
                spawnRotation = bossSpawn.rotation;
            }
            else if (useProceduralSpawns)
            {
                spawnPos = GetProceduralSpawnPosition(usedSpawnPositions);
            }
            else
            {
                Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
                spawnPos = GetSpawnPositionOnNavMesh(sp.position, 5f);
                spawnRotation = sp.rotation;
            }

            usedSpawnPositions.Add(spawnPos);

            GameObject enemy = Instantiate(prefabToSpawn, spawnPos, spawnRotation);

            AssignEnemyReferences(enemy, spawnPos);
        }

        Debug.Log($"Wave {currentWave} started: {enemyCount} enemies.");
    }

    void AssignEnemyReferences(GameObject enemy, Vector3 spawnPos)
    {
        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null)
            ai.target = playerTransform;

        BossAI bossAI = enemy.GetComponent<BossAI>();
        if (bossAI != null)
            bossAI.target = playerTransform;

        if (ai == null && bossAI == null)
            Debug.LogWarning($"{enemy.name} missing EnemyAI or BossAI component.");

        var agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null)
        {
            agent.enabled = true;

            if (agent.isOnNavMesh)
            {
                agent.Warp(spawnPos);
                agent.isStopped = false;
            }
            else
            {
                Debug.LogWarning($"{enemy.name} spawned off NavMesh at {spawnPos}");
            }
        }

        EnemyHealth eh = enemy.GetComponent<EnemyHealth>();
        if (eh != null)
            eh.manager = this;
        else
            Debug.LogWarning($"{enemy.name} missing EnemyHealth component.");
    }

    private Vector3 GetProceduralSpawnPosition(List<Vector3> usedPositions)
    {
        Vector3 center = arenaCenter != null ? arenaCenter.position : transform.position;

        for (int i = 0; i < spawnAttempts; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 randomPoint = center + new Vector3(randomCircle.x, 0f, randomCircle.y);

            if (!NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                continue;

            Vector3 spawnPos = hit.position;

            if (playerTransform != null)
            {
                float distFromPlayer = Vector3.Distance(spawnPos, playerTransform.position);

                if (distFromPlayer < minDistanceFromPlayer)
                    continue;
            }

            bool tooCloseToOtherEnemy = false;

            foreach (Vector3 used in usedPositions)
            {
                if (Vector3.Distance(spawnPos, used) < minDistanceBetweenEnemies)
                {
                    tooCloseToOtherEnemy = true;
                    break;
                }
            }

            if (tooCloseToOtherEnemy)
                continue;

            return spawnPos;
        }

        Debug.LogWarning("Could not find procedural spawn point. Falling back to arena center.");
        return GetSpawnPositionOnNavMesh(center, 10f);
    }

    public void OnEnemyKilled(int points)
    {
        if (roundEnded) return;

        score += points;
        ui?.SetScore(score);

        enemiesAlive--;

        if (enemiesAlive <= 0)
        {
            waveInProgress = false;

            if (currentWave >= maxWaves)
            {
                WinLevel();
                return;
            }

            nextWaveTime = Time.time + timeBetweenWaves;
        }
    }

    void WinLevel()
    {
        if (roundEnded) return;

        roundEnded = true;

        RoundTimer timer = FindFirstObjectByType<RoundTimer>();

        if (timer != null)
            timer.AllEnemiesDefeated();
        else
            Debug.LogError("RoundTimer missing in scene!");
    }

    public void EndRoundFromTimer()
    {
        roundEnded = true;
    }

    private Vector3 GetSpawnPositionOnNavMesh(Vector3 desiredPos, float maxDistance = 5f)
    {
        if (NavMesh.SamplePosition(desiredPos, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
            return hit.position;

        Debug.LogWarning($"Spawn point not near NavMesh: {desiredPos}. Using raw position.");
        return desiredPos;
    }

    public void ReturnHome()
    {
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        SceneManager.LoadScene("MainMenu");
    }
}