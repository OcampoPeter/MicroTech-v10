using System.Collections.Generic; // lets us use List
using UnityEngine; // Unity basics
using UnityEngine.InputSystem; // lets us use the new Input System (Keyboard)
using UnityEngine.SceneManagement; // lets us load scenes

public class PauseMenu : MonoBehaviour // opens and closes the pause menu and runs its buttons
{
    [Header("Drag these in (this script must NOT be on the PauseCanvas)")] // Inspector title
    public GameObject pauseCanvas; // the PauseCanvas that holds the whole pause menu
    [Tooltip("Optional: the Settings Menu on PauseSettingsLink. Makes the menu always open on the buttons.")] // hint in the Inspector
    public SettingsMenu settingsMenu; // the settings switcher

    [Header("Settings")] // Inspector title
    public Key toggleKey = Key.Escape; // the key that opens and closes the menu
    [Tooltip("The exact name of your Main Menu scene. It must be in the Build Profiles scene list.")] // hint in the Inspector
    public string mainMenuSceneName = "MainMenu"; // the scene the Quit button loads
    public bool freezeCameraLook = true; // true = the mouse look is frozen while paused

    public static bool IsOpen { get; private set; } // other scripts can check if the menu is open

    private float savedTimeScale = 1f; // the time scale before we paused
    private CursorLockMode savedLock; // the cursor lock before we paused
    private bool savedVisible; // the cursor visibility before we paused
    private readonly List<Behaviour> frozenLook = new List<Behaviour>(); // the mouse look scripts we switched off

    void Start() // runs once when the scene starts
    {
        IsOpen = false; // the menu starts closed
        pauseCanvas.SetActive(false); // hide the whole pause menu
    }

    void Update() // runs every frame
    {
        if (Keyboard.current == null) return; // no keyboard, do nothing
        if (IsOpen && Time.timeScale != 0f) Time.timeScale = 0f; // keep the game paused while the menu is open

        if (!Keyboard.current[toggleKey].wasPressedThisFrame) return; // the key was not pressed this frame
        if (IsOpen) Resume(); // the menu is open, so close it
        else if (Time.timeScale > 0f && !LoadingScreen.IsLoading) Open(); // open it only if nothing else paused the game
    }

    void Open() // opens the pause menu
    {
        savedTimeScale = Time.timeScale; // remember the normal speed
        savedLock = Cursor.lockState; // remember the cursor lock
        savedVisible = Cursor.visible; // remember if the cursor was visible
        Time.timeScale = 0f; // stop the game time
        Cursor.lockState = CursorLockMode.None; // free the cursor
        Cursor.visible = true; // show the cursor
        FreezeLook(true); // freeze the mouse look
        pauseCanvas.SetActive(true); // show the pause menu
        if (settingsMenu != null) settingsMenu.CloseSettings(); // always open on the buttons, not on settings
        IsOpen = true; // remember that it is open
    }

    public void Resume() // called by the Resume button and the toggle key
    {
        if (!IsOpen) return; // already closed
        IsOpen = false; // remember that it is closed
        pauseCanvas.SetActive(false); // hide the pause menu
        FreezeLook(false); // free the mouse look
        Time.timeScale = savedTimeScale; // go back to the normal speed
        Cursor.lockState = savedLock; // put the cursor lock back
        Cursor.visible = savedVisible; // put the cursor visibility back
    }

    public void Restart() // called by the Restart button
    {
        Resume(); // put time, cursor and mouse look back first
        if (MazeLoader.Instance != null && MazeLoader.Instance.IsInMaze) MazeLoader.Instance.RestartMaze(); // reload only the maze, the TS room stays
        else SceneManager.LoadScene(SceneManager.GetActiveScene().name); // no maze loader, so reload this scene
    }

    public void QuitToMainMenu() // called by the Quit button
    {
        Resume(); // put time, cursor and mouse look back first
        Time.timeScale = 1f; // make sure time is running in the menu
        Cursor.lockState = CursorLockMode.None; // the main menu needs a free cursor
        Cursor.visible = true; // show the cursor
        if (MazeLoader.Instance != null) Destroy(MazeLoader.Instance.gameObject); // remove the maze loader so the next game starts clean
        SceneManager.LoadScene(mainMenuSceneName); // load the Main Menu and close every other scene
    }

    void FreezeLook(bool freeze) // switches the camera mouse look off or back on
    {
        if (!freezeCameraLook) return; // this is turned off in the Inspector
        if (freeze) // freezing
        {
            foreach (Unity.Cinemachine.CinemachineInputAxisController c in FindObjectsByType<Unity.Cinemachine.CinemachineInputAxisController>(FindObjectsSortMode.None)) // every mouse look script
            {
                if (!c.enabled) continue; // it was already off, so leave it alone
                c.enabled = false; // switch it off
                frozenLook.Add(c); // remember to switch it back on
            }
        }
        else // freeing
        {
            foreach (Behaviour b in frozenLook) if (b != null) b.enabled = true; // switch back on only what we switched off
            frozenLook.Clear(); // forget the list
        }
    }

    void OnDestroy() // runs when this object is destroyed
    {
        if (!IsOpen) return; // nothing to undo
        IsOpen = false; // the menu is gone
        Time.timeScale = savedTimeScale; // never leave the game paused
    }
}