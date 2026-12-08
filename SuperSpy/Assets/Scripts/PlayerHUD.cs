using UnityEngine;
using UnityEngine.SceneManagement;   // Needed to reload the scene when restarting

// Draws the health bar, crosshair, and death screen. Attach to the player.
public class PlayerHUD : MonoBehaviour
{
    Health health;   // The player's Health script, found on this same object
    bool died;       // True once the player has died

    void Start()
    {
        health = GetComponent<Health>();
    }

    // OnEnable / OnDisable are the right place to start and stop listening
    // to a broadcast. "+=" means "tell me when this happens."
    void OnEnable() { Health.OnPlayerDied += HandleDeath; }
    void OnDisable() { Health.OnPlayerDied -= HandleDeath; }

    // This function runs when the Health script broadcasts OnPlayerDied.
    void HandleDeath()
    {
        died = true;
        Time.timeScale = 0f;                       // Freezes the whole game
        Cursor.lockState = CursorLockMode.None;    // Gives you your mouse back
        Cursor.visible = true;
    }

    void Update()
    {
        // Even with the game frozen, key presses are still detected.
        if (died && Input.GetKeyDown(KeyCode.R))
        {
            Time.timeScale = 1f;   // Unfreeze BEFORE reloading
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    // OnGUI draws simple 2D shapes and text on top of the screen.
    void OnGUI()
    {
        if (health == null) return;

        // ----- Crosshair: two thin white rectangles in the center -----
        float cx = Screen.width / 2f;
        float cy = Screen.height / 2f;
        GUI.color = Color.white;
        GUI.DrawTexture(new Rect(cx - 8, cy - 1, 16, 2), Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(cx - 1, cy - 8, 2, 16), Texture2D.whiteTexture);

        // ----- Health bar (top-left corner) -----
        // pct is 1.0 at full health and 0.0 at none.
        float pct = Mathf.Clamp01(health.Current / health.maxHealth);

        // Dark box behind the bar
        GUI.color = Color.black;
        GUI.DrawTexture(new Rect(18, 18, 254, 34), Texture2D.whiteTexture);

        // The colored bar. Its width shrinks as health drops,
        // and the color fades from green (healthy) to red (low).
        GUI.color = Color.Lerp(Color.red, Color.green, pct);
        GUI.DrawTexture(new Rect(22, 22, 246 * pct, 26), Texture2D.whiteTexture);

        // The exact number next to the bar
        GUI.color = Color.white;
        GUIStyle hp = new GUIStyle(GUI.skin.label);
        hp.fontSize = 20;
        hp.fontStyle = FontStyle.Bold;
        GUI.Label(new Rect(280, 18, 150, 34), Mathf.CeilToInt(health.Current) + " HP", hp);

        // ----- Death screen -----
        if (died)
        {
            // A dark overlay across the whole screen
            GUI.color = new Color(0f, 0f, 0f, 0.7f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;

            // GUIStyle controls how text looks (size, alignment, color)
            GUIStyle big = new GUIStyle(GUI.skin.label);
            big.fontSize = 64;
            big.alignment = TextAnchor.MiddleCenter;
            big.normal.textColor = Color.red;
            GUI.Label(new Rect(0, cy - 60, Screen.width, 80), "YOU DIED", big);

            GUIStyle small = new GUIStyle(big);
            small.fontSize = 28;
            small.normal.textColor = Color.white;
            GUI.Label(new Rect(0, cy + 20, Screen.width, 50), "Press R to restart", small);
        }
    }
}