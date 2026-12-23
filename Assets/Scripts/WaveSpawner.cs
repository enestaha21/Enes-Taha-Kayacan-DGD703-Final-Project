using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

/// <summary>Runs the timed waves followed by the boss wave.</summary>
public class WaveSpawner : MonoBehaviour
{
    [SerializeField] private WaveDefinition[] waves;
    [SerializeField] private Enemy bossPrefab;
    [SerializeField] private Enemy bossMinionPrefab;
    [SerializeField] private float bossMinionInterval = 4f;
    [SerializeField] private float spawnRadius = 19f;
    [SerializeField] private float breakBetweenWaves = 1.5f;
    [SerializeField] private TurretHealth turret;
    [SerializeField] private HudController hud;

    private readonly List<Enemy> aliveEnemies = new List<Enemy>();

    public event Action<Enemy> EnemyKilled;
    public event Action BossDefeated;

    public IReadOnlyList<Enemy> AliveEnemies => aliveEnemies;

    private void Start()
    {
        StartCoroutine(RunWaves());
    }

    public void StopSpawning()
    {
        StopAllCoroutines();
    }

    public void ClearEnemies()
    {
        foreach (Enemy enemy in aliveEnemies.ToArray())
        {
            enemy.Explode();
        }
    }

    private IEnumerator RunWaves()
    {
        for (int i = 0; i < waves.Length; i++)
        {
            hud.SetWave($"WAVE {i + 1} / {waves.Length}");
            yield return new WaitForSeconds(breakBetweenWaves);
            yield return RunTimedWave(waves[i]);
        }

        hud.SetWave("BOSS WAVE");
        hud.SetTimer("BOSS INCOMING", 0f);
        yield return new WaitForSeconds(breakBetweenWaves);
        yield return RunBossWave();
        BossDefeated?.Invoke();
    }

    private IEnumerator RunTimedWave(WaveDefinition wave)
    {
        float remaining = wave.Duration;
        float nextSpawn = 0f;

        while (remaining > 0f)
        {
            hud.SetTimer("WAVE ENDS IN", remaining);
            nextSpawn -= Time.deltaTime;
            if (nextSpawn <= 0f)
            {
                nextSpawn = wave.SpawnInterval;
                Spawn(wave.EnemyPrefabs[Random.Range(0, wave.EnemyPrefabs.Length)]);
            }

            yield return null;
            remaining -= Time.deltaTime;
        }

        hud.SetTimer("CLEAR REMAINING", 0f);
        while (aliveEnemies.Count > 0) yield return null;
    }

    private IEnumerator RunBossWave()
    {
        Enemy boss = Spawn(bossPrefab);
        boss.HealthChanged += hud.SetBossHealth;
        hud.ShowBossBar(true);

        float elapsed = 0f;
        float nextMinion = bossMinionInterval;

        while (aliveEnemies.Contains(boss))
        {
            hud.SetTimer("BOSS FIGHT", elapsed);
            if (elapsed >= nextMinion)
            {
                nextMinion += bossMinionInterval;
                Spawn(bossMinionPrefab);
            }

            yield return null;
            elapsed += Time.deltaTime;
        }

        hud.ShowBossBar(false);
    }

    private Enemy Spawn(Enemy prefab)
    {
        float angle = Random.Range(0f, Mathf.PI * 2f);
        Vector3 offset = new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * spawnRadius;
        Enemy enemy = Instantiate(prefab, turret.transform.position + offset, Quaternion.LookRotation(-offset), transform);
        enemy.Initialize(turret);
        enemy.Killed += OnEnemyKilled;
        enemy.Removed += OnEnemyRemoved;
        aliveEnemies.Add(enemy);
        return enemy;
    }

    private void OnEnemyKilled(Enemy enemy)
    {
        EnemyKilled?.Invoke(enemy);
    }

    private void OnEnemyRemoved(Enemy enemy)
    {
        aliveEnemies.Remove(enemy);
    }
}
