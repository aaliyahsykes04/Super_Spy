using UnityEngine;

// The player's "bag". For now it holds one thing: the briefcase.
public class PlayerInventory : MonoBehaviour
{
    // True once the player has picked up the briefcase.
    // "public" lets other scripts (like the escape zone) read it.
    public bool hasBriefcase;

    // The icon in the bag slot. You'll drag the BriefcaseIcon object into this
    // slot in the Inspector, so the script knows which object to show and hide.
    public GameObject briefcaseIcon;

    void Start()
    {
        // The bag starts empty, so hide the icon.
        // The "if" check stops an error if nothing has been dragged in yet.
        if (briefcaseIcon != null) briefcaseIcon.SetActive(false);
    }

    // The briefcase calls this when the player walks into it.
    public void PickUpBriefcase()
    {
        hasBriefcase = true;
        if (briefcaseIcon != null) briefcaseIcon.SetActive(true);   // Show the icon
    }
}