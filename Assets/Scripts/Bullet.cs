// Bullet.cs
// Attach this to the Bullet prefab.
// Detects trigger collisions and calls TakeDamage on whatever it hits.

using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Bullet Settings")]
    public int damage = 25;

    // Tag of the object that fired this bullet — used to prevent self-hits.
    // Set to "Player" for player bullets; you can extend this for enemy bullets.
    public string ownerTag = "Player";

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Don't hit the object that fired this bullet
        if (other.CompareTag(ownerTag)) return;

        // Try to deal damage
        Health health = other.GetComponent<Health>();
        if (health != null)
        {
            health.TakeDamage(damage);
        }

        // Destroy the bullet on any contact (walls, enemies, etc.)
        Destroy(gameObject);
    }
}
