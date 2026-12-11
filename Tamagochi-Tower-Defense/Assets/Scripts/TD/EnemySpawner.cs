using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class SpecialEnemy
{
    public string name = "Enemic";
    public GameObject prefab;
    [Min(1)] public int unlockWave = 2;
    [Min(0.01f), Tooltip("Pes relatiu respecte als altres especials desbloquejats")] public float weight = 1f;
}

public class EnemySpawner : MonoBehaviour
{
    public static EnemySpawner main;

    [Header("References")]
    [SerializeField] private GameObject[] enemyPrefabs;          // [0] = enemic bàsic
    [SerializeField] private SpecialEnemy[] specialEnemies;

    [Header("Attributes")]
    [SerializeField] private int baseEnemies = 8;
    [SerializeField] private float enemiesPerSecond = 0.5f;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private float difficultyScalingFactor = 0.75f;

    [Header("Progressió per oleada")]
    [SerializeField, Tooltip("Enemics/segon que s'afegeixen a cada oleada")] private float spawnRateIncreasePerWave = 0.1f;
    [SerializeField] private float maxEnemiesPerSecond = 3f;
    [SerializeField, Range(0f, 1f), Tooltip("Probabilitat de no-bàsic a la primera oleada on n'hi ha")] private float specialChanceStart = 0.2f;
    [SerializeField, Range(0f, 1f), Tooltip("Probabilitat extra de no-bàsic per cada oleada següent")] private float specialChancePerWave = 0.08f;
    [SerializeField, Range(0f, 1f)] private float maxSpecialChance = 0.7f;

    public static UnityEvent onEnemyDestroy = new UnityEvent();

    private int currentWave = 1;
    private float timeSinceLastSpawn;
    private int enemiesLeftToSpawn;
    private bool isSpawning = false;
    private float pausedUntil;

    private float CurrentEnemiesPerSecond =>
        Mathf.Min(maxEnemiesPerSecond, enemiesPerSecond + (currentWave - 1) * spawnRateIncreasePerWave);

    private void Awake()
    {
        main = this;
    }

    private void OnDestroy()
    {
        if (main == this) main = null;
    }

    private void Start()
    {
        StartCoroutine(StartWave());
    }

    private void Update()
    {
        if (!isSpawning) return;
        if (Time.time < pausedUntil) return; // pausa tras perder una vida

        timeSinceLastSpawn += Time.deltaTime;

        if (timeSinceLastSpawn >= (1f / CurrentEnemiesPerSecond) && enemiesLeftToSpawn > 0)
        {
            SpawnEnemy();
            enemiesLeftToSpawn--;
            timeSinceLastSpawn = 0f;
        }

        if (enemiesLeftToSpawn == 0 && EnemyMovement.Active.Count == 0)
        {
            EndWave();
        }
    }

    /// <summary>Elimina todos los enemigos en pantalla y bloquea la generación durante "seconds".</summary>
    public void ClearEnemiesAndPause(float seconds)
    {
        var list = new List<EnemyMovement>(EnemyMovement.Active);
        foreach (var e in list)
        {
            e.IsDead = true; // las torres dejan de apuntarle
            Destroy(e.gameObject);
        }

        timeSinceLastSpawn = 0f;
        pausedUntil = Time.time + seconds;
    }

    private IEnumerator StartWave()
    {
        yield return new WaitForSeconds(timeBetweenWaves);
        isSpawning = true;
        enemiesLeftToSpawn = EnemiesPerWave();
    }

    private void EndWave()
    {
        isSpawning = false;
        timeSinceLastSpawn = 0f;
        currentWave++;
        StartCoroutine(StartWave());
    }

    private void SpawnEnemy()
    {
        Instantiate(PickPrefab(), LevelManager.main.startPoint.position, Quaternion.identity);
    }

    /// <summary>Bàsic per defecte; a mesura que avancen les oleades surten més especials.</summary>
    private GameObject PickPrefab()
    {
        GameObject basic = enemyPrefabs[0];
        if (specialEnemies == null || specialEnemies.Length == 0) return basic;

        int firstSpecialWave = int.MaxValue;
        float totalWeight = 0f;
        foreach (var s in specialEnemies)
        {
            if (s.prefab == null) continue;
            firstSpecialWave = Mathf.Min(firstSpecialWave, s.unlockWave);
            if (currentWave >= s.unlockWave) totalWeight += s.weight;
        }
        if (totalWeight <= 0f) return basic;

        float chance = Mathf.Clamp(
            specialChanceStart + (currentWave - firstSpecialWave) * specialChancePerWave,
            0f, maxSpecialChance);
        if (Random.value >= chance) return basic;

        float roll = Random.value * totalWeight;
        foreach (var s in specialEnemies)
        {
            if (s.prefab == null || currentWave < s.unlockWave) continue;
            roll -= s.weight;
            if (roll <= 0f) return s.prefab;
        }
        return basic;
    }

    private int EnemiesPerWave()
    {
        return Mathf.RoundToInt(baseEnemies * Mathf.Pow(currentWave, difficultyScalingFactor));
    }
}