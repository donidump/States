// SimpleUIManager.cs
// Attach this to a single "UIManager" empty GameObject in the scene.
//
// INTENTIONAL BUGS FOR STUDENT EXERCISE:
// BUG A: StartGame() only hides the Main Menu canvas — enemies already
//        spawned are already running, and player input was never blocked.
// BUG C: The 'P' key toggles the Pause Canvas visually, but
//        Time.timeScale is NEVER set to 0, so everything keeps running.

using UnityEngine;
using UnityEngine.InputSystem; // NEW Input System — read keyboard via Keyboard.current

public class SimpleUIManager : MonoBehaviour
{
    [Header("Canvas References")]
    public GameObject mainMenuCanvas;
    public GameObject pauseCanvas;
    public GameObject gameOverCanvas;

    private bool isPaused = false;

    private void Start()
    {
        // -------------------------------------------------------
        // BUG A:
        // We show the Main Menu, but we do NOT disable player
        // input or stop enemy spawners. Everything is already live.
        // -------------------------------------------------------
        if (mainMenuCanvas  != null) mainMenuCanvas.SetActive(true);
        if (pauseCanvas     != null) pauseCanvas.SetActive(false);
        if (gameOverCanvas  != null) gameOverCanvas.SetActive(false);
    }

    private void Update()
    {
        // Detect 'P' key using New Input System
        if (Keyboard.current != null && Keyboard.current.pKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    // -------------------------------------------------------
    // Called by the "Start Game" button on the Main Menu Canvas.
    // BUG A: Simply hides the menu. Does NOT set a game state,
    //        does NOT initialise a spawn system, does NOT block
    //        input during the menu — enemies were already moving.
    // -------------------------------------------------------
    public void StartGame()
    {
        if (mainMenuCanvas != null)
        {
            mainMenuCanvas.SetActive(false);
            Debug.Log("SimpleUIManager: Main Menu hidden.");
        }
    }

    // -------------------------------------------------------
    // BUG C: Shows/hides the Pause Canvas but NEVER touches
    // Time.timeScale. The game world keeps simulating normally.
    // A correct implementation would also set:
    //   Time.timeScale = isPaused ? 0f : 1f;
    // -------------------------------------------------------
    private void TogglePause()
    {
        isPaused = !isPaused;

        if (pauseCanvas != null)
        {
            pauseCanvas.SetActive(isPaused);
            Debug.Log($"SimpleUIManager: Pause canvas {(isPaused ? "shown" : "hidden")}. " +
                      $"(BUG C: Time.timeScale is still {Time.timeScale} — game is NOT paused!)");
        }
    }
}
