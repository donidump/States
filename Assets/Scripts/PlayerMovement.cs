// PlayerMovement.cs
// INTENTIONAL BUGS FOR STUDENT EXERCISE:
// BUG A: Player can move and rotate toward the mouse even when Main Menu is active.
// BUG C: Player continues moving even when Pause Canvas is shown (Time.timeScale NOT set to 0).
// BUG D: Player continues moving even after death (no state check).

using UnityEngine;
using UnityEngine.InputSystem;  // NEW Input System

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    // --- Private References ---
    private Rigidbody2D rb;
    private Vector2 moveInput;

    // Reference to the generated Input Actions class
    private PlayerControls controls;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        // Instantiate the generated C# class from the Input Action Asset
        controls = new PlayerControls();
    }

    private void OnEnable()
    {
        // Enable the Gameplay action map
        controls.Gameplay.Enable();

        // Subscribe to the Move action's callback
        controls.Gameplay.Move.performed += OnMovePerformed;
        controls.Gameplay.Move.canceled  += OnMoveCanceled;
    }

    private void OnDisable()
    {
        controls.Gameplay.Move.performed -= OnMovePerformed;
        controls.Gameplay.Move.canceled  -= OnMoveCanceled;

        controls.Gameplay.Disable();
    }

    // --- Input Callbacks ---

    private void OnMovePerformed(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();
    }

    private void OnMoveCanceled(InputAction.CallbackContext ctx)
    {
        moveInput = Vector2.zero;
    }

    private void FixedUpdate()
    {
        // -------------------------------------------------------
        // BUG A / BUG C / BUG D:
        // There is NO check here for game state (Menu, Paused, GameOver).
        // A correct implementation would check a GameManager state
        // and early-return if the state is not "Playing".
        // -------------------------------------------------------
        rb.linearVelocity = moveInput * moveSpeed;
    }

    private void Update()
    {
        // Rotate player to face the mouse cursor
        RotateTowardsMouse();
    }

    private void RotateTowardsMouse()
    {
        // -------------------------------------------------------
        // BUG A / BUG D:
        // Player rotates toward mouse cursor even on the Main Menu
        // and even after death. No state check is performed.
        // -------------------------------------------------------

        // Get current mouse position in world space using the New Input System
        Vector2 mouseScreenPos = Mouse.current.position.ReadValue();
        Vector2 mouseWorldPos  = Camera.main.ScreenToWorldPoint(mouseScreenPos);

        Vector2 direction = mouseWorldPos - (Vector2)transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg - 90f;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }
}
