// Health.cs
// Attach this to BOTH the Player and Enemy prefabs.
//
// INTENTIONAL BUGS FOR STUDENT EXERCISE:
// BUG D (Player): On death, GameOverCanvas is shown but:
//   - The player GameObject is NOT disabled.
//   - Player input (movement + shooting) is NOT stopped.
//   - Enemies are NOT stopped or destroyed.
//   - Time.timeScale is NOT changed.
//   The player can keep shooting from their "grave".

using UnityEngine;

public class Health : MonoBehaviour
{
    [Header("Health Settings")]
    public int maxHealth = 100;

    // -------------------------------------------------------
    // BUG D:
    // Only filled in on the Player's Health component.
    // Leave empty on Enemy prefab.
    // -------------------------------------------------------
    [Header("Player-Only: UI Reference")]
    public GameObject gameOverCanvas;   // Drag the GameOverCanvas here (Player only)

    private int currentHealth;

    private void Start()
    {
        currentHealth = maxHealth;
    }

    /// <summary>
    /// Call this from a bullet's collision handler to deal damage.
    /// </summary>
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        Debug.Log($"{gameObject.name} took {amount} damage. HP remaining: {currentHealth}");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // --- Enemy death ---
        if (gameObject.CompareTag("Enemy"))
        {
            Destroy(gameObject);
            return;
        }

        // --- Player death ---
        // -------------------------------------------------------
        // BUG D:
        // We ONLY show the Game Over canvas.
        // The player GameObject stays active, Rigidbody2D keeps simulating,
        // and the PlayerControls input callbacks remain subscribed.
        // A correct fix: gameObject.SetActive(false), or set a GameManager
        // state to GameState.GameOver to block all input handling.
        // -------------------------------------------------------
        if (gameOverCanvas != null)
        {
            gameOverCanvas.SetActive(true);
            Debug.Log("Player died");
        }
        else
        {
            Debug.LogWarning("Health (Player): gameOverCanvas reference is not assigned!");
        }
    }
}
