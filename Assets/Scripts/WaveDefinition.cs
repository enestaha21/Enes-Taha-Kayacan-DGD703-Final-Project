using System;
using UnityEngine;

/// <summary>Inspector data for one timed wave.</summary>
[Serializable]
public class WaveDefinition
{
    [SerializeField] private float duration = 15f;
    [SerializeField] private float spawnInterval = 1.4f;
    [SerializeField] private Enemy[] enemyPrefabs;

    public float Duration => duration;
    public float SpawnInterval => spawnInterval;
    public Enemy[] EnemyPrefabs => enemyPrefabs;
}
