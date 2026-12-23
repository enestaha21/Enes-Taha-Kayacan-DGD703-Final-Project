using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Rotates the turret head toward the cursor and fires.</summary>
public class TurretController : MonoBehaviour
{
    [SerializeField] private Camera aimCamera;
    [SerializeField] private Transform head;
    [SerializeField] private Transform barrel;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Projectile projectilePrefab;
    [SerializeField] private float turnSpeed = 900f;
    [SerializeField] private float fireInterval = 0.17f;
    [Tooltip("Off = hold Left Click to fire.")]
    [SerializeField] private bool autoFire = true;

    private float nextShotTime;

    private void Update()
    {
        if (GameManager.Instance.State != GameState.Playing || Mouse.current == null) return;

        AimAtCursor();

        bool wantsToFire = autoFire || Mouse.current.leftButton.isPressed;
        if (wantsToFire && Time.time >= nextShotTime) Fire();
    }

    private void AimAtCursor()
    {
        // The plane sits at muzzle height so shots pass exactly under the cursor.
        Plane aimPlane = new Plane(Vector3.up, muzzle.position);
        Ray ray = aimCamera.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (!aimPlane.Raycast(ray, out float distance)) return;

        Vector3 direction = ray.GetPoint(distance) - head.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.05f) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        head.rotation = Quaternion.RotateTowards(head.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    private void Fire()
    {
        nextShotTime = Time.time + fireInterval;
        Instantiate(projectilePrefab, muzzle.position, muzzle.rotation);

        barrel.DOKill(true);
        barrel.DOPunchPosition(Vector3.back * 0.2f, 0.12f, 4).SetLink(gameObject);

        if (AudioManager.Instance != null) AudioManager.Instance.PlayShoot();
    }
}
