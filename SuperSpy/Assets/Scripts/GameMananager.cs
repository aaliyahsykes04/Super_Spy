using System.Collections.Generic;   // Needed for List (a resizable list of things)
using UnityEngine;
using UnityEngine.UI;                // Needed for the Button type

// Runs the start screen. Attach this to an empty object called GameManager.
public class GameManager : MonoBehaviour
{
    // Drag these two objects in from the Hierarchy in the Inspector.
    public GameObject startScreen;
    public Button startButton;

    // How many seconds the "Find the abandoned building" message stays up.
    public float bannerSeconds = 5f;

    // "static" means this value is shared and survives a scene reload. That is how
    // the game remembers you already saw the start screen, so pressing R after
    // dying skips it. It resets each time you press Play in the editor.
    static bool alreadyStarted;

    // The scripts we switch off while the start screen is up, listed by name.
    // PlayerHUD and ObjectiveText are on the list so the health bar and objective
    // text don't draw on top of the start screen.
    string[] frozenNames = { "FirstPersonLook", "FirstPersonMovement", "Jump",
                             "Crouch", "Zoom", "PlayerShooter", "PlayerHUD", "ObjectiveText" };

    // Remembers which scripts we switched off, so we can switch the same ones back on.
    List<MonoBehaviour> frozen = new List<MonoBehaviour>();

    float bannerUntil;   // Game time when the big message disappears

    void Start()
    {
        // Connect the START button to the BeginGame function below.
        if (startButton != null) startButton.onClick.AddListener(BeginGame);

        if (alreadyStarted)
            BeginGame();      // Restart: skip the menu and jump straight into the game
        else
            FreezeGame();     // First launch: show the menu and wait
    }

    void FreezeGame()
    {
        Time.timeScale = 0f;                       // Freezes time, so enemies stand still
        Cursor.lockState = CursorLockMode.None;    // Gives you the mouse back for the button
        Cursor.visible = true;
        if (startScreen != null) startScreen.SetActive(true);

        // Look through every script in the scene. If its name is on our list and
        // it is switched on, switch it off and remember it.
        foreach (MonoBehaviour m in FindObjectsOfType<MonoBehaviour>())
            foreach (string n in frozenNames)
                if (m != this && m.enabled && m.GetType().Name == n)
                {
                    m.enabled = false;
                    frozen.Add(m);
                }
    }

    void BeginGame()
    {
        alreadyStarted = true;
        if (startScreen != null) startScreen.SetActive(false);   // Hide the menu

        // Switch back on every script we switched off.
        foreach (MonoBehaviour m in frozen)
            if (m != null) m.enabled = true;
        frozen.Clear();

        Time.timeScale = 1f;                        // Let time run again
        Cursor.lockState = CursorLockMode.Locked;   // Hide the mouse for aiming
        Cursor.visible = false;

        bannerUntil = Time.time + bannerSeconds;    // Start the message timer
    }

    // Draws the big message while the timer is running.
    void OnGUI()
    {
        if (Time.time >= bannerUntil) return;

        GUIStyle big = new GUIStyle(GUI.skin.label);
        big.fontSize = 48;
        big.fontStyle = FontStyle.Bold;
        big.alignment = TextAnchor.MiddleCenter;

        GUIStyle small = new GUIStyle(GUI.skin.label);
        small.fontSize = 26;
        small.alignment = TextAnchor.MiddleCenter;

        DrawShadowed(new Rect(0, Screen.height * 0.22f, Screen.width, 70),
                     "FIND THE ABANDONED BUILDING", big, Color.yellow);
        DrawShadowed(new Rect(0, Screen.height * 0.22f + 70, Screen.width, 50),
                     "Look for the building with the boarded-up windows.", small, Color.white);
    }

    // Draws text twice, black shifted 2 pixels and then the real color on top,
    // so it stays readable on any background.
    void DrawShadowed(Rect r, string text, GUIStyle style, Color color)
    {
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);
        style.normal.textColor = color;
        GUI.Label(r, text, style);
    }
}
