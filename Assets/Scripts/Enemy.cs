using DG.Tweening.Core.Easing;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int maxHP = 2;
    public float moveSpeed = 3.5f;
    public int damageToTurret = 10;
    public int scoreValue = 10;
    public bool isBoss = false;

    private int _currentHP;
    private Transform _target;

    private void Start()
    {
        _currentHP = maxHP;
        GameObject turret = GameObject.FindGameObjectWithTag("Player");
        if (turret != null) _target = turret.transform;

        if (isBoss)
            GameManager.Instance.UpdateBossHP(_currentHP, maxHP);
    }

    private void Update()
    {
        if (_target == null) return;

        Vector3 dir = (_target.position - transform.position).normalized;
        dir.y = 0f;
        transform.position += dir * moveSpeed * Time.deltaTime;
        transform.LookAt(new Vector3(_target.position.x, transform.position.y, _target.position.z));
    }

    public void TakeDamage(int amount)
    {
        _currentHP -= amount;
        if (isBoss)
            GameManager.Instance.UpdateBossHP(_currentHP, maxHP);

        if (_currentHP <= 0)
        {
            GameManager.Instance.AddScore(scoreValue);
            if (isBoss) GameManager.Instance.OnBossDefeated();
            if (AudioManager.Instance != null) AudioManager.Instance.PlayExplosion();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (other.TryGetComponent<TurretController>(out TurretController turret))
                turret.TakeDamage(damageToTurret);

            if (!isBoss) Destroy(gameObject);
        }
    }
}
