using UnityEngine;

/// <summary>Straight-flying bullet that damages the first enemy it touches.</summary>
[RequireComponent(typeof(Rigidbody))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private Rigidbody body;
    [SerializeField] private float speed = 28f;
    [SerializeField] private int damage = 1;
    [SerializeField] private float lifetime = 1.2f;

    private bool hasHit;

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void FixedUpdate()
    {
        body.MovePosition(body.position + transform.forward * (speed * Time.fixedDeltaTime));
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasHit) return;

        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        hasHit = true;
        enemy.TakeDamage(damage);
        Destroy(gameObject);
    }
}
