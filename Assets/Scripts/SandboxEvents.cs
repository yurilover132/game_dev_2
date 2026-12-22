using UnityEngine;

[RequireComponent(typeof(SpaceMovement), typeof(Rigidbody2D))]
public class SandboxEvents : MonoBehaviour
{
    public LayerMask solidMask;
    public LayerMask hazardMask;
    public float impulse = 3f;
    public float recoverySeconds = .25f;
    public int collisionCount, zoneCount, hazardCount;
    public bool rayHit, shapeHit;
    Rigidbody2D rb;
    SpaceMovement mover;
    RaycastHit2D[] hits = new RaycastHit2D[8];
    ContactFilter2D filter;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        mover = GetComponent<SpaceMovement>();
        filter = new ContactFilter2D();
        filter.SetLayerMask(solidMask);
        filter.useTriggers = false;
    }
    void FixedUpdate()
    {
        Vector2 v = rb.linearVelocity;
        float speed = v.magnitude;
        rayHit = shapeHit = false;
        if (speed < .01f) return;
        float distance = speed * Time.fixedDeltaTime + .30f;
        // TODO 5: query a ray from rb.position in the direction of v,
        // using distance and solidMask; set rayHit.
        // TODO 6: cast the Rigidbody2D shape using filter and hits;
        // set shapeHit when at least one hit is returned.
        Debug.DrawRay(rb.position, v.normalized * distance,
                      shapeHit ? Color.red : Color.green);
    }
    void OnCollisionEnter2D(Collision2D other)
    {
        collisionCount++;
        if ((hazardMask.value & (1 << other.gameObject.layer)) != 0 &&
            other.contactCount > 0)
        {
            hazardCount++;
            // TODO 7: invoke mover.Knockback using a contact normal,
            // impulse and recoverySeconds.
        }
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        zoneCount++;
        Debug.Log("Zone entered: " + other.name);
    }
}
