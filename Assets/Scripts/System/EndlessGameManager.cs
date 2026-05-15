using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

public class EndlessGameManager : MonoBehaviour
{
    [Header("Player Spawn")]
    public GameObject playerPrefab;
    public Transform playerSpawnPoint;
    public bool spawnPlayerOnStart = true;

    private GameObject playerInstance;
    private Transform playerTransform;

    [Header("Enemy Setup")]
    public GameObject enemyPrefab;
    public GameObject bossPrefab;

    [Header("Procedural Spawn Settings")]
    public Transform arenaCenter;
    public float spawnRadius = 60f;
    public float minDistanceFromPlayer = 15f;
    public float minDistanceBetweenEnemies = 5f;
    public int spawnAttempts = 50;

    [Header("Endless Settings")]
    public float totalTime = 600f;
    public float timeBetweenPhases = 3f;
    public int startEnemies = 4;
    public int enemiesIncreasePerPhase = 1;

    [Header("Runtime")]
    public int currentPhase = 0;
    public int score = 0;

    private int enemiesAlive = 0;
    private bool phaseInProgress = false;
    private bool roundEnded = false;
    private float nextPhaseTime = 0f;
    private float timeRemaining;

    [Header("UI")]
    public UIManager ui;
    public VictoryUI victoryUI;

    void Start()
    {
        Time.timeScale = 1f;
        timeRemaining = totalTime;

        ScoreSystem.SetCurrentLevel("Level3");

        if (ui == null)
            ui = FindFirstObjectByType<UIManager>();

        if (victoryUI == null)
            victoryUI = FindFirstObjectByType<VictoryUI>();

        ui?.SetWave(currentPhase);
        ui?.SetScore(score);

        if (spawnPlayerOnStart)
            SpawnPlayer();

        nextPhaseTime = Time.time + 1f;
    }

    void Update()
    {
        if (roundEnded) return;

        timeRemaining -= Time.deltaTime;

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndEndlessRun();
            return;
        }

        if (playerTransform == null) return;

        if (!phaseInProgress && Time.time >= nextPhaseTime)
        {
            StartNextPhase();
        }
    }

    public void SpawnPlayer()
    {
        if (playerPrefab == null || playerSpawnPoint == null)
        {
            Debug.LogError("EndlessGameManager: Player prefab or spawn point missing!");
            return;
        }

        Vector3 spawnPos = GetSpawnPositionOnNavMesh(playerSpawnPoint.position, 5f);
        playerInstance = Instantiate(playerPrefab, spawnPos, playerSpawnPoint.rotation);
        playerTransform = playerInstance.transform;

        var camFollow = FindFirstObjectByType<CameraFollow>();
        if (camFollow != null)
            camFollow.target = playerTransform;
    }

    void StartNextPhase()
    {
        currentPhase++;
        ui?.SetWave(currentPhase);

        int bossCount = GetBossCountForPhase(currentPhase);
        int normalEnemyCount = bossCount > 0 ? 0 : startEnemies + (currentPhase - 1) * enemiesIncreasePerPhase;

        enemiesAlive = bossCount + normalEnemyCount;
        phaseInProgress = true;

        List<Vector3> usedSpawnPositions = new List<Vector3>();

        for (int i = 0; i < normalEnemyCount; i++)
        {
            SpawnEnemy(enemyPrefab, usedSpawnPositions);
        }

        for (int i = 0; i < bossCount; i++)
        {
            SpawnEnemy(bossPrefab, usedSpawnPositions);
        }

        Debug.Log($"Phase {currentPhase} started. Enemies: {normalEnemyCount}, Bosses: {bossCount}");
    }

    int GetBossCountForPhase(int phase)
    {
        if (phase == 5 || phase == 10)
            return 1;

        if (phase >= 16)
        {
            return 2 + ((phase - 16) / 9);
        }

        return 0;
    }

    void SpawnEnemy(GameObject prefab, List<Vector3> usedSpawnPositions)
    {
        if (prefab == null) return;

        Vector3 spawnPos = GetProceduralSpawnPosition(usedSpawnPositions);
        usedSpawnPositions.Add(spawnPos);

        GameObject enemy = Instantiate(prefab, spawnPos, Quaternion.identity);

        EnemyAI ai = enemy.GetComponent<EnemyAI>();
        if (ai != null)
            ai.target = playerTransform;

        BossAI bossAI = enemy.GetComponent<BossAI>();
        if (bossAI != null)
            bossAI.target = playerTransform;

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null && agent.isOnNavMesh)
        {
            agent.Warp(spawnPos);
            agent.isStopped = false;
        }

        EnemyHealth eh = enemy.GetComponent<EnemyHealth>();
        if (eh != null)
            eh.endlessManager = this;
    }

    public void OnEnemyKilled(int points)
    {
        if (roundEnded) return;

        score += points;
        ui?.SetScore(score);

        enemiesAlive--;

        if (enemiesAlive <= 0)
        {
            phaseInProgress = false;
            nextPhaseTime = Time.time + timeBetweenPhases;
        }
    }

    void EndEndlessRun()
    {
        roundEnded = true;

        ScoreSystem.SetLastResult(score, 0f, true);

        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        if (victoryUI != null)
            victoryUI.Show(score, 0f, true);
    }

    Vector3 GetProceduralSpawnPosition(List<Vector3> usedPositions)
    {
        Vector3 center = arenaCenter != null ? arenaCenter.position : transform.position;

        for (int i = 0; i < spawnAttempts; i++)
        {
            Vector2 randomCircle = Random.insideUnitCircle * spawnRadius;
            Vector3 randomPoint = center + new Vector3(randomCircle.x, 0f, randomCircle.y);

            if (!NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, 5f, NavMesh.AllAreas))
                continue;

            Vector3 spawnPos = hit.position;

            if (playerTransform != null && Vector3.Distance(spawnPos, playerTransform.position) < minDistanceFromPlayer)
                continue;

            bool tooClose = false;

            foreach (Vector3 used in usedPositions)
            {
                if (Vector3.Distance(spawnPos, used) < minDistanceBetweenEnemies)
                {
                    tooClose = true;
                    break;
                }
            }

            if (!tooClose)
                return spawnPos;
        }

        return GetSpawnPositionOnNavMesh(center, 10f);
    }

    Vector3 GetSpawnPositionOnNavMesh(Vector3 desiredPos, float maxDistance)
    {
        if (NavMesh.SamplePosition(desiredPos, out NavMeshHit hit, maxDistance, NavMesh.AllAreas))
            return hit.position;

        return desiredPos;
    }

    public void ReturnHome()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}