using UnityEngine;

public class PlayerShooter : MonoBehaviour
{

    public float damage = 20f; //damage per shot
    public float range = 60f; //how far the player can shoot
    public float fireRate = 0.25f;   //Seconds between shots 

    LineRenderer tracer; // The cyan line shows where player is shooting
    float nextShot;  //Game time when the player is allowed to shoot again
    void Start()
    {
        // create the tracer line in code , so that we can see where the player is shooting
        tracer = gameObject.AddComponent<LineRenderer>();
        tracer.positionCount = 2; // a line needs a start point and end point, so we need 2 positions
        tracer.startWidth = 0.03f; //line thickness at the start of the line
        tracer.endWidth = 0.03f; //line thickness at the end of the line
        // a built-in shader that draws a simple colored line, no lighting or shadows
        tracer.material = new Material(Shader.Find("Sprites/Default"));
        tracer.startColor = Color.cyan;
        tracer.endColor = Color.cyan;
        tracer.enabled = false;  //hidden until a shot is fired   
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0) && Time.time >= nextShot) //if the player is holding down the left mouse button and it is time to shoot again
        {
            nextShot = Time.time + fireRate; //set the time when the player can shoot again
            Shoot(); //call the Shoot function
        }
    }

    void Shoot()
    {
        // A ray from the camera straight ahead (the center of your screen).
        Vector3 origin = transform.position;
        Vector3 dir = transform.forward;

        // Where the tracer starts: a bit forward, right, and down,
        // so it looks like it comes from a gun instead of your eyeball.
        Vector3 muzzle = origin + transform.forward * 0.5f
                                + transform.right * 0.25f
                                - transform.up * 0.2f;

        // If nothing is hit, the tracer goes the full range.
        Vector3 end = origin + dir * range;

        RaycastHit hit;
        // QueryTriggerInteraction.Ignore makes the ray skip invisible trigger zones.
        if (Physics.Raycast(origin, dir, out hit, range, ~0, QueryTriggerInteraction.Ignore))
        {
            end = hit.point;   // The tracer stops where the bullet landed

            // Tell whatever was hit to run its TakeDamage function.
            // This is the same function the Health script has on the thugs.
            hit.collider.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver);
        }

        // Draw the line, then hide it again after 0.06 seconds.
        tracer.SetPosition(0, muzzle);
        tracer.SetPosition(1, end);
        tracer.enabled = true;
        CancelInvoke("HideTracer");
        Invoke("HideTracer", 0.06f);
    }

    void HideTracer()
    {
        tracer.enabled = false;
    }

}
