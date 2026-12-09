using UnityEngine;
using UnityEngine.UI;                // Needed for the Button type
using UnityEngine.SceneManagement;   // Needed to reload the scene

// Attach this to the EscapeZone object (the invisible box in the hole in the wall).
public class EscapeZone : MonoBehaviour
{
    // You'll drag these three objects in from the Hierarchy in the Inspector.
    public GameObject winScreen;
    public Button playAgainButton;
    public Button quitButton;

    Collider zone;        // This object's box collider (its size is the winning area)
    PlayerInventory bag;  // The player's bag, to check for the briefcase
    bool won;             // Becomes true once the player has escaped
    float reminderUntil;  // Game time until which the "need the briefcase" message shows

    void Start()
    {
        zone = GetComponent<Collider>();
        bag = FindObjectOfType<PlayerInventory>();

        // Hide the win screen at the start of the game.
        if (winScreen != null) winScreen.SetActive(false);

        // Connect the buttons to the functions below. This does the same job as
        // setting up "On Click" by hand in the Inspector.
        if (playAgainButton != null) playAgainButton.onClick.AddListener(PlayAgain);
        if (quitButton != null) quitButton.onClick.AddListener(QuitGame);
    }

    void Update()
    {
        if (won || zone == null || bag == null || Camera.main == null) return;

        // Is the player's head inside the invisible box?
        // Bounds.Contains is a simple "is this point inside the box" check.
        if (zone.bounds.Contains(Camera.main.transform.position))
        {
            if (bag.hasBriefcase)
                Win();
            else
                reminderUntil = Time.time + 0.5f;   // Keeps the reminder showing while they stand here
        }
    }

    void Win()
    {
        won = true;
        if (winScreen != null) winScreen.SetActive(true);   // Show the win screen

        Time.timeScale = 0f;                       // Freeze the game
        Cursor.lockState = CursorLockMode.None;    // Give the mouse back so the buttons work
        Cursor.visible = true;

        // Switch off the player's controls so the camera doesn't spin and clicks
        // don't fire the gun while the buttons are being used. We find them by
        // script name, so this works whatever their code looks like inside.
        string[] controls = { "FirstPersonLook", "FirstPersonMovement", "Jump", "Crouch", "PlayerShooter" };
        foreach (MonoBehaviour m in FindObjectsOfType<MonoBehaviour>())
            foreach (string n in controls)
                if (m.GetType().Name == n) m.enabled = false;
    }

    void PlayAgain()
    {
        Time.timeScale = 1f;   // Unfreeze BEFORE reloading
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void QuitGame()
    {
        Application.Quit();    // Closes the built game (does nothing inside the Unity editor)
    }

    // Shows a hint if the player tries to leave without the briefcase.
    void OnGUI()
    {
        if (won || Time.time >= reminderUntil) return;

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 32;
        style.fontStyle = FontStyle.Bold;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.yellow;
        GUI.Label(new Rect(0, Screen.height * 0.35f, Screen.width, 60),
                  "You can't leave without the briefcase!", style);
    }
}