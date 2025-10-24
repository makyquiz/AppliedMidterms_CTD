using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Prefabs")]
    public Enemy asteroidPrefab;
    public Enemy cometPrefab;
    public Enemy meteorPrefab;

    [Header("Path Settings")]
    public Transform[] pathPoints; 

    [Header("Wave Settings")]
    public int totalWaves = 10;
    public float delayBetweenWaves = 3f;
    public float firstWaveDelay = 5f;
    private bool isCountingDown = false;


    [Header("Wave UI")]
    public TMP_Text waveText;
    public TMP_Text countdownText;

    [HideInInspector] public List<Enemy> activeEnemies = new List<Enemy>();

    private int currentWave = 0;
    public int CurrentWaveNumber => currentWave;

    private bool isSpawning = false;

    void Start()
    {
        UpdateWaveUI();
        if (countdownText != null)
            StartCoroutine(WaveCountdown(firstWaveDelay));
    }

    void Update()
    {
        activeEnemies.RemoveAll(e => e == null);

        if (!isSpawning && !isCountingDown && activeEnemies.Count == 0 && currentWave < totalWaves)
        {
            StartCoroutine(WaveCountdown(delayBetweenWaves));
        }
    }


    private IEnumerator WaveCountdown(float delay)
    {
        isCountingDown = true;

        if (countdownText != null)
        {
            countdownText.gameObject.SetActive(true);
        }

        float timer = delay;

        while (timer > 0)
        {
            if (countdownText != null)
                countdownText.text = $"Next wave in {Mathf.CeilToInt(timer)}s";

            timer -= Time.deltaTime;
            yield return null;
        }

        if (countdownText != null)
        {
            countdownText.text = "";
            countdownText.gameObject.SetActive(false);
        }

        isCountingDown = false; 
        StartNextWave();
    }

    private void StartNextWave()
    {
        if (currentWave < totalWaves)
        {
            currentWave++;
            UpdateWaveUI();
            StartCoroutine(SpawnWave(currentWave));
        }
    }

    private IEnumerator SpawnWave(int wave)
    {
        isSpawning = true;

        switch (wave)
        {
            case 1:
                yield return StartCoroutine(SpawnEnemies(asteroidPrefab, 5, 3f));
                break;
            case 2:
                yield return StartCoroutine(SpawnEnemies(asteroidPrefab, 10, 3f));
                break;
            case 3:
                yield return StartCoroutine(SpawnEnemies(asteroidPrefab, 15, 3f));
                break;
            case 4:
                yield return StartCoroutine(SpawnEnemies(asteroidPrefab, 2, 3f));
                yield return new WaitForSeconds(1f);
                yield return StartCoroutine(SpawnEnemies(cometPrefab, 3, 0.5f));
                break;
            case 5:
                yield return StartCoroutine(SpawnEnemies(asteroidPrefab, 4, 3f));
                yield return new WaitForSeconds(1f);
                yield return StartCoroutine(SpawnEnemies(cometPrefab, 2, 0.5f));
                break;
            case 6:
                yield return StartCoroutine(SpawnEnemies(cometPrefab, 5, 1f));
                break;
            case 7:
                yield return StartCoroutine(SpawnEnemies(asteroidPrefab, 4, 3f));
                yield return new WaitUntil(() => activeEnemies.Count == 0);
                yield return StartCoroutine(SpawnEnemies(meteorPrefab, 1, 0f));
                break;
            case 8:
                yield return StartCoroutine(SpawnEnemies(meteorPrefab, 3, 0.5f));
                break;
            case 9:
                yield return StartCoroutine(SpawnEnemies(meteorPrefab, 6, 0.5f));
                break;
            case 10:
                StartCoroutine(SpawnEnemies(asteroidPrefab, 5, 0.5f));
                StartCoroutine(SpawnEnemies(cometPrefab, 5, 0.5f));
                yield return StartCoroutine(SpawnEnemies(meteorPrefab, 5, 0.5f));
                break;
        }

        isSpawning = false;
    }

    private IEnumerator SpawnEnemies(Enemy prefab, int count, float interval)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnEnemy(prefab);
            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnEnemy(Enemy prefab)
    {
        if (!prefab || pathPoints.Length < 4)
        {
            return;
        }

        Vector3 offset = new Vector3(Random.Range(-0.3f, 0.3f), Random.Range(-0.3f, 0.3f), 0);
        Enemy newEnemy = Instantiate(prefab, pathPoints[0].position + offset, Quaternion.identity);

        CubicLerp path = newEnemy.GetComponent<CubicLerp>();
        if (path)
        {
            path.pointA = pathPoints[0];
            path.pointB = pathPoints[1];
            path.pointC = pathPoints[2];
            path.pointD = pathPoints[3];
            path.timeToEnd = 5f;
            path.useCubic = true;
        }

        activeEnemies.Add(newEnemy);
    }

    private void UpdateWaveUI()
    {
        if (waveText != null)
            waveText.text = $"Wave {currentWave}/{totalWaves}";
    }
}
