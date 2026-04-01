// EnemyAI.cs
// INTENTIONAL BUGS FOR STUDENT EXERCISE:
// BUG B: Enemies find the player and immediately start chasing,
//        even when the Main Menu or Pause screen is active.
//        No game state check is ever performed.

using UnityEngine;

public class EnemyAI : MonoBehaviour
{
    [Header("Enemy Settings")]
    public float moveSpeed = 2f;

    // -------------------------------------------------------
    // BUG B:
    // The player reference is grabbed immediately in Start().
    // If an enemy spawner creates enemies while on the Main Menu,
    // this will find the player and begin the chase loop in Update.
    // A correct version would check game state before doing anything.
    // -------------------------------------------------------
    private Transform playerTransform;

    private void Start()
    {
        // Grab the player by tag — works any time, including during Main Menu
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogWarning("EnemyAI: Could not find a GameObject with tag 'Player'.");
        }
    }

    private void Update()
    {
        // -------------------------------------------------------
        // BUG B / BUG C:
        // Enemy moves every frame with no state check.
        // Because Time.timeScale is never set to 0 (Bug C),
        // pausing the game visually does NOT stop this movement.
        // A correct implementation checks GameManager.State here.
        // -------------------------------------------------------
        if (playerTransform == null) return;

        // Move step-by-step toward the player each frame
        Vector2 direction = (playerTransform.position - transform.position).normalized;
        transform.Translate(direction * moveSpeed * Time.deltaTime);

        // Rotate to face the player
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
