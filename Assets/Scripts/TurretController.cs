using DG.Tweening.Core.Easing;
using UnityEngine;

public class TurretController : MonoBehaviour
{
    [Header("Combat")]
    public GameObject bulletPrefab;
    public Transform firePoint;
    public float fireRate = 0.25f;

    [Header("Health")]
    public int maxHP = 100;
    private int _currentHP;
    private float _fireTimer;
    private Camera _mainCam;

    private void Start()
    {
        _mainCam = Camera.main;
        _currentHP = maxHP;
        GameManager.Instance.UpdateTurretHP(_currentHP, maxHP);
    }

    private void Update()
    {
        if (GameManager.Instance.IsGameOver || GameManager.Instance.IsPaused) return;

        AimAtMouse();
        AutoFire();
    }

    private void AimAtMouse()
    {
        Ray ray = _mainCam.ScreenPointToRay(Input.mousePosition);
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);

        if (groundPlane.Raycast(ray, out float distance))
        {
            Vector3 hitPoint = ray.GetPoint(distance);
            Vector3 lookPos = new Vector3(hitPoint.x, transform.position.y, hitPoint.z);
            transform.LookAt(lookPos);
        }
    }

    private void AutoFire()
    {
        _fireTimer -= Time.deltaTime;
        if (_fireTimer <= 0f)
        {
            Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);
            _fireTimer = fireRate;
            if (AudioManager.Instance != null) AudioManager.Instance.PlayShoot();
        }
    }

    public void TakeDamage(int amount)
    {
        _currentHP = Mathf.Max(0, _currentHP - amount);
        GameManager.Instance.UpdateTurretHP(_currentHP, maxHP);
        GameManager.Instance.ShakeHPBar();

        if (_currentHP <= 0)
            GameManager.Instance.EndGame(false);
    }
}
