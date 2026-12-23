using System;
using UnityEngine;

/// <summary>Turret hit points.</summary>
public class TurretHealth : MonoBehaviour
{
    [SerializeField] private int maxHealth = 100;

    public event Action<int, int> Damaged;
    public event Action Died;

    public int MaxHealth => maxHealth;
    public int CurrentHealth { get; private set; }

    private void Awake()
    {
        CurrentHealth = maxHealth;
    }

    public void TakeDamage(int amount)
    {
        if (CurrentHealth <= 0) return;

        CurrentHealth = Mathf.Max(0, CurrentHealth - amount);
        Damaged?.Invoke(CurrentHealth, maxHealth);
        if (AudioManager.Instance != null) AudioManager.Instance.PlayHit();
        if (CurrentHealth == 0) Died?.Invoke();
    }
}
