using System;
using DG.Tweening;
using UnityEngine;

/// <summary>Walks to the turret. Normal enemies explode on contact, the boss stays and attacks.</summary>
public class Enemy : MonoBehaviour
{
    [SerializeField] private int maxHealth = 2;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private int damage = 10;
    [SerializeField] private int scoreValue = 10;
    [SerializeField] private float stopDistance = 1.8f;
    [SerializeField] private bool isBoss;
    [SerializeField] private float bossAttackInterval = 1f;
    [SerializeField] private Transform visual;
    [SerializeField] private GameObject explosionPrefab;

    private TurretHealth target;
    private int currentHealth;
    private float nextAttackTime;
    private bool isRemoved;

    public event Action<float> HealthChanged;
    public event Action<Enemy> Killed;
    public event Action<Enemy> Removed;

    public int ScoreValue => scoreValue;

    public void Initialize(TurretHealth turret)
    {
        target = turret;
        currentHealth = maxHealth;
    }

    private void Update()
    {
        if (target == null || GameManager.Instance.State != GameState.Playing) return;

        Vector3 toTarget = target.transform.position - transform.position;
        toTarget.y = 0f;

        if (toTarget.magnitude > stopDistance)
        {
            transform.position += toTarget.normalized * (moveSpeed * Time.deltaTime);
        }
        else if (!isBoss)
        {
            target.TakeDamage(damage);
            Explode();
        }
        else if (Time.time >= nextAttackTime)
        {
            nextAttackTime = Time.time + bossAttackInterval;
            Punch(0.2f);
            target.TakeDamage(damage);
        }
    }

    public void TakeDamage(int amount)
    {
        if (isRemoved || GameManager.Instance.State != GameState.Playing) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        HealthChanged?.Invoke(currentHealth / (float)maxHealth);

        if (currentHealth > 0)
        {
            Punch(0.12f);
            return;
        }

        Killed?.Invoke(this);
        Explode();
    }

    public void Explode()
    {
        if (isRemoved) return;

        isRemoved = true;
        Instantiate(explosionPrefab, visual.position, Quaternion.identity);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
        Removed?.Invoke(this);
        Destroy(gameObject);
    }

    private void Punch(float strength)
    {
        visual.DOKill(true);
        visual.DOPunchScale(Vector3.one * strength, 0.15f).SetLink(gameObject);
    }
}
