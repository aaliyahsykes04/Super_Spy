using UnityEngine;

public class Health : MonoBehaviour
{

    public float maxHealth = 30f; // how much damage the thug can take before dying
    public bool isEnemy = true; // whether this health component belongs to an enemy or not

    float current; //health left right now
    bool isDead;  //remember if this character is dead, so we don't try to kill them again

    public static event System.Action OnEnemyKilled; //event that is called when an enemy is killed, so that other scripts can listen for it

    // Start is called before the first frame update
    void Start()
    {
        current = maxHealth; //start with full health
    }

    // Update is called once per frame
    public void TakeDamage(float amount)
    {
        if (isDead) return; //if already dead, don't do anything
        current -= amount; //reduce health by the amount of damage taken
        if(current <= 0f) //if health is zero or below, then the character is dead
        {
            Die();
        }

    }

    void Die ()
    {
        isDead = true; //remember that this character is dead, so we don't try to kill them again
        
        if(isEnemy) //if this is an enemy, then we want to notify other scripts that an enemy was killed
        {
            //Stop the thug from shooting, so that it doesn't keep shooting after it is dead
            ThugShooter shooter = GetComponent<ThugShooter>(); //get the ThugShooter component on this game object, if it has one
            if (shooter != null) shooter.enabled = false;

            //turn off the collider, so that the player can't bump into the dead thug and get stuck
            Collider c = GetComponent<Collider>(); //get the collider on this game object, if it has one
            if (c != null) c.enabled = false;

            transform.Rotate(Vector3.right, 90f); //rotate the dead thug to lie flat on the ground

            if (OnEnemyKilled != null) OnEnemyKilled(); //call the event to notify other scripts that an enemy was killed

            Destroy(gameObject, 3f); //destroy the dead thug after 3 seconds, so that it doesn't clutter up the scene

        }
    }
}
