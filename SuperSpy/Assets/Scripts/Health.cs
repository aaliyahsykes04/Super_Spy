using UnityEngine;

// Put this on anything that can be hurt: thugs and the player.
public class Health : MonoBehaviour
{
    public float maxHealth = 30f;   // How much damage it takes to kill this thing
    public bool isEnemy = true;     // Tick for thugs. Leave OFF for the player.

    float current;   // Health left right now
    bool isDead;     // Remembers if we've died, so death only happens once

    // Two "radio broadcasts". Other scripts can listen for them.
    public static event System.Action OnEnemyKilled;
    public static event System.Action OnPlayerDied;

    // Read-only windows into the private values, so the HUD can read them
    // but can't change them. "get" means "you may read this."
    public float Current { get { return current; } }
    public bool IsDead { get { return isDead; } }

    // Awake runs even before Start, so health is set before anything reads it.
    void Awake()
    {
        current = maxHealth;
    }

    // The thug and player shots call this by name through SendMessage("TakeDamage", ...).
    public void TakeDamage(float amount)
    {
        if (isDead) return;      // Already dead, ignore extra hits
        current -= amount;       // Subtract the damage
        if (current <= 0f) Die();
    }

    void Die()
    {
        isDead = true;

        if (isEnemy)
        {
            // Stop him shooting. GetComponent finds another script on this same object.
            ThugShooter shooter = GetComponent<ThugShooter>();
            if (shooter != null) shooter.enabled = false;

            // Turn off his collider so you can't bump into or shoot a corpse.
            Collider c = GetComponent<Collider>();
            if (c != null) c.enabled = false;

            // Tip him over onto his back. The pivot is at his feet, so he falls like a log.
            transform.Rotate(-90f, 0f, 0f);

            // Tell anyone listening that an enemy died (the level counter, later).
            if (OnEnemyKilled != null) OnEnemyKilled();

            // Remove the body from the game after 3 seconds.
            Destroy(gameObject, 3f);
        }
        else
        {
            // This is the player. Tell anyone listening (our HUD) that we died.
            if (OnPlayerDied != null) OnPlayerDied();
        }
    }
}