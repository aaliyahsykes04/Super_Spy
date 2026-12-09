using UnityEngine;

// Attach this to the Briefcase object in the scene.
// The player walks up to it and presses E to pick it up.
public class BriefcasePickup : MonoBehaviour
{
    // How close (in meters) the player must be to pick it up.
    public float pickupRange = 2.5f;

    PlayerInventory bag;   // The player's bag script (found automatically)
    bool inRange;          // True while the player is close enough

    void Start()
    {
        // Find the one PlayerInventory in the scene, the one on your Player object.
        bag = FindObjectOfType<PlayerInventory>();
    }

    void Update()
    {
        // Stop if we can't find the bag or the camera.
        if (bag == null || Camera.main == null) return;

        // Distance between the player's eyes (the camera) and the briefcase.
        // The camera follows the player's real position, so we use it instead of the Player object.
        //inRange = Vector3.Distance(Camera.main.transform.position, transform.position) <= pickupRange;
        //We had to replace this with the code below because the briefcase model is not centered on its transform, so the distance check was wrong.

        // Find the middle of the visible briefcase model, wherever it sits.
        Renderer r = GetComponentInChildren<Renderer>();
        Vector3 center = (r != null) ? r.bounds.center : transform.position;
        inRange = Vector3.Distance(Camera.main.transform.position, center) <= pickupRange;

        // GetKeyDown is true only on the single frame the key goes down.
        if (inRange && Input.GetKeyDown(KeyCode.E))
        {
            bag.PickUpBriefcase();       // Put it in the bag (shows the icon)
            gameObject.SetActive(false); // Hide the briefcase and stop this script
        }
    }

    // OnGUI draws the "Press E" message on the screen.
    void OnGUI()
    {
        if (!inRange) return;   // Only show it when the player is close

        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 28;
        style.alignment = TextAnchor.MiddleCenter;
        style.normal.textColor = Color.white;

        // A text box that spans the whole screen width, 65% of the way down.
        GUI.Label(new Rect(0, Screen.height * 0.65f, Screen.width, 50),
                  "Press E to pick up the briefcase", style);
    }
}