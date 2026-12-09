using UnityEngine;

// Shows the current objective at the top of the screen, plus a big banner
// for a few seconds after the player picks up the briefcase.
// Attach this to the Player, on the same object as PlayerInventory.
public class ObjectiveText : MonoBehaviour
{
    PlayerInventory bag;    // The player's bag (found on this same object)
    bool hadBriefcase;      // What the bag held on the previous frame
    float bannerUntil;      // Game time when the big banner should disappear

    void Start()
    {
        bag = GetComponent<PlayerInventory>();
    }

    void Update()
    {
        if (bag == null) return;

        // The frame the bag goes from empty to holding the briefcase,
        // start a 5-second banner.
        if (bag.hasBriefcase && !hadBriefcase)
            bannerUntil = Time.time + 5f;

        // Remember this frame's state so we can compare next frame.
        hadBriefcase = bag.hasBriefcase;
    }

    void OnGUI()
    {
        if (bag == null) return;

        // The "? :" picks one of two texts: the first if hasBriefcase is true,
        // the second if it's false.
        string objective = bag.hasBriefcase
            ? "OBJECTIVE: Escape through the hole in the wall on the 4th floor"
            : "OBJECTIVE: Find the black briefcase";

        // Small text near the top of the screen
        GUIStyle small = new GUIStyle(GUI.skin.label);
        small.fontSize = 24;
        small.alignment = TextAnchor.MiddleCenter;
        DrawShadowed(new Rect(0, 15, Screen.width, 40), objective, small, Color.white);

        // Big banner, only while the timer hasn't run out
        if (Time.time < bannerUntil)
        {
            GUIStyle big = new GUIStyle(GUI.skin.label);
            big.fontSize = 40;
            big.fontStyle = FontStyle.Bold;
            big.alignment = TextAnchor.MiddleCenter;
            DrawShadowed(new Rect(0, Screen.height * 0.25f, Screen.width, 60),
                "BRIEFCASE ACQUIRED!", big, Color.yellow);
            DrawShadowed(new Rect(0, Screen.height * 0.25f + 60, Screen.width, 50),
                "Escape through the hole in the wall on the 4th floor!", small, Color.white);
        }
    }

    // Draws text twice: a black copy shifted 2 pixels, then the colored text
    // on top, so it stays readable on any background.
    void DrawShadowed(Rect r, string text, GUIStyle style, Color color)
    {
        style.normal.textColor = Color.black;
        GUI.Label(new Rect(r.x + 2, r.y + 2, r.width, r.height), text, style);
        style.normal.textColor = color;
        GUI.Label(r, text, style);
    }
}