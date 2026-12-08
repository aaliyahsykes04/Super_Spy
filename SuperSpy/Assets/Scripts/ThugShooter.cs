using UnityEngine;

public class ThugShooter : MonoBehaviour
{
    // These will show up in the inspector for easy tweaking
    public float detectRange = 25f; // how far away a thug can see the player
    public float fireInterval = 1.2f; // how often the thug fires
    public float damage = 10f; // how much damage the thug deals
    public float spreadDegrees = 3f; // how much the bullets spread
    public float turnSpeed = 6f; // how fast the thug turns to face the player

    //where the bullets come from, relative to the thug's position
    public Vector3 muzzleOffset = new Vector3(0f, 1.3f, 1.2f);

    // only used internally, not exposed to the inspector
    Transform player; // player's postion
    Collider playerCol;//the player's collider, used to get the center of the player
    LineRenderer tracer; //draw the red line when a shot is fired
    float nextShot;// the game time when allowed to fire again

    void Start() // runs once , when the thug is created
    {
        GameObject p = GameObject.FindWithTag("Player"); //find the object named "Player" in the scene, which is the player character
        if (p != null)
        {
            player = p.transform; //grab a collider from the player **
            playerCol = p.GetComponentInChildren<Collider>();
        }


        tracer = gameObject.AddComponent<LineRenderer>();// add a line renderer to the thug, which will be used to draw the red line when a shot is fired
        tracer.positionCount = 2; // a line needs a start point and end point, so we need 2 positions
        tracer.startWidth = 0.03f; //line thickness at the start of the line
        tracer.endWidth = 0.03f; //line thickness at the end of the line

        // a built-in shader that draws a simple colored line, no lighting or shadows
        tracer.material = new Material(Shader.Find("Sprites/Default"));
        tracer.startColor = Color.red;
        tracer.endColor = Color.red;
        tracer.enabled = false;  //hidden until a shot is fired 

        //wait a random amount of time before the first shot, so that not all thugs fire at the same time
        nextShot = Time.time + Random.Range(0.5f, 1.5f);
    }

    void Update()// runs every frame
    {

        //if we never found the player, there is nothing to do, so just return
        if (player == null || playerCol == null) return;

        //aim at the center of the player, so that we can hit them even if they are crouching or jumping
        Vector3 target = playerCol.bounds.center;

        //get the position of the muzzle, and the direction to the player
        Vector3 muzzle = transform.TransformPoint(muzzleOffset);

        //get the vector from the muzzle to the player
        Vector3 toPlayer = target - muzzle;

        // if the player is too far away, or if the thug can't see the player, then return
        if (toPlayer.magnitude > detectRange) return;

        // if the thug can't see the player, then return
        if (!CanSee(muzzle, toPlayer)) return;


        // flatten the vector to the player so that we only turn on the y axis, and then rotate towards the player
        Vector3 flat = new Vector3(toPlayer.x, 0f, toPlayer.z);
        if (flat.sqrMagnitude > 0.01f)
        {
            //rotate towards the player, but only on the y axis
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                Quaternion.LookRotation(flat),
                turnSpeed * Time.deltaTime);
        }


        //if it has been long enough since the last shot, then fire again
        if (Time.time >= nextShot)
        {
            Shoot(muzzle, toPlayer);
            nextShot = Time.time + fireInterval;
        }
    }


    //returns true if a staight line from the thug to the player doesn't hit anything else first
    bool CanSee(Vector3 from, Vector3 dir)
    {
        RaycastHit hit;// cast a ray from the thug to the player, and see if it hits anything

        // "raycast' fires an invisible ray from the thug to the player, and returns true if it hits something, and false if it doesn't hit anything
        if (Physics.Raycast(from, dir.normalized, out hit, detectRange))
            return IsPlayer(hit.collider);
        return false; // the ray didn't hit anything, so the thug can't see the player
    }

    bool IsPlayer(Collider c)// checks if the collider is the player or a child of the player, so that we can hit the player even if they are crouching or jumping
    {
        return c.transform == player || c.transform.IsChildOf(player);
    }

    //fires a shot from the thug's muzzle towards the player, with some random spread
    void Shoot(Vector3 muzzle, Vector3 toPlayer)
    {
        // add some random spread to the direction of the shot, so that not all shots hit the player
        // insideunitysphere returns a random point inside a unit sphere, which we can use to add some random spread to the shot and nudge the aim direction to it
        Vector3 dir = (toPlayer.normalized +
            Random.insideUnitSphere * Mathf.Tan(spreadDegrees * Mathf.Deg2Rad)).normalized;

        // if shot hits nothing, tracer just goes the full distance, otherwise it stops at the hit point
        Vector3 end = muzzle + dir * detectRange;

        RaycastHit hit;
        if (Physics.Raycast(muzzle, dir, out hit, detectRange))
        {
            end = hit.point; // the end of the tracer is where the raycast hit something
            if (IsPlayer(hit.collider))
                player.SendMessage("TakeDamage", damage, SendMessageOptions.DontRequireReceiver); // if the raycast hit the player, then send a message to the player to take damage
        }

        //draw the tracer line from the muzzle to the end point
        tracer.SetPosition(0, muzzle);
        tracer.SetPosition(1, end);
        tracer.enabled = true;

        // hide the tracer after a short delay, so that it looks like a bullet is flying through the air
        CancelInvoke("HideTracer");
        Invoke("HideTracer", 0.08f);
    }

    //called by Invoke to hide the tracer after a short delay
    void HideTracer()
    {
        tracer.enabled = false;
    }
}
