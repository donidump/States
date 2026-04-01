// PlayerShooting.cs
// INTENTIONAL BUGS FOR STUDENT EXERCISE:
// BUG A: Player can shoot even when Main Menu Canvas is visible.
// BUG C: Player can shoot even when Pause Canvas is visible.
// BUG D: Player can shoot even after dying (no state check, input still active).

using UnityEngine;
using UnityEngine.InputSystem; // NEW Input System

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting Settings")]
    public GameObject bulletPrefab;
    public Transform  firePoint;         // Empty child GameObject at gun tip
    public float      bulletForce = 10f;

    private PlayerControls controls;

    private void Awake()
    {
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        controls.Gameplay.Enable();

        // Subscribe to the Shoot action — fires on button press
        controls.Gameplay.Shoot.performed += OnShootPerformed;
    }

    private void OnDisable()
    {
        controls.Gameplay.Shoot.performed -= OnShootPerformed;
        controls.Gameplay.Disable();
    }

    private void OnShootPerformed(InputAction.CallbackContext ctx)
    {
        // -------------------------------------------------------
        // BUG A / BUG C / BUG D:
        // This method fires regardless of game state.
        // A correct GameManager check would guard this entire method,
        // e.g.: if (GameManager.Instance.State != GameState.Playing) return;
        // -------------------------------------------------------
        Shoot();
    }

    private void Shoot()
    {
        if (bulletPrefab == null || firePoint == null)
        {
            Debug.LogWarning("PlayerShooting: bulletPrefab or firePoint is not assigned!");
            return;
        }

        // Spawn the bullet at the firePoint
        GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        // Push the bullet forward using its Rigidbody2D
        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            // "up" in local space because the capsule's tip points along +Y
            rb.AddForce(firePoint.up * bulletForce, ForceMode2D.Impulse);
        }

        // Destroy the bullet after 3 seconds to avoid memory leaks
        Destroy(bullet, 3f);
    }
}
