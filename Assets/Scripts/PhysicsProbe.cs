using UnityEngine;

// Attach to a square with a 0.5 x 0.5 BoxCollider2D and Dynamic Rigidbody2D.
// Use a separate scene with no other colliders. One Play session = one trial.
[RequireComponent(typeof(Rigidbody2D), typeof(BoxCollider2D))]
public class PhysicsProbe : MonoBehaviour
{
    public enum Test { Mass, Gravity, Damping, Friction, Bounce, Tunneling }
    public Test test;
    [Min(0)] public float value = 1f;
    public bool continuous;
    Rigidbody2D rb;
    BoxCollider2D box;
    PhysicsMaterial2D material;
    Vector2 start;
    int steps;
    bool hit, done;
    int hitStep;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        box = GetComponent<BoxCollider2D>();
        rb.bodyType = RigidbodyType2D.Dynamic;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;
        rb.mass = 1f; rb.gravityScale = 0f; rb.linearDamping = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Discrete;
        rb.linearVelocity = Vector2.zero;
        material = new PhysicsMaterial2D("Trial Material")
        { friction = 0f, bounciness = 0f };
        box.sharedMaterial = material;
        switch (test)
        {
            case Test.Mass:
                rb.mass = Mathf.Max(0.01f, value); rb.position = Vector2.zero;
                break;
            case Test.Gravity:
                rb.gravityScale = value; rb.position = new Vector2(0, 3.25f);
                MakeSurface(new Vector2(0, -.25f), new Vector2(40, .5f));
                break;
            case Test.Damping:
                rb.position = Vector2.zero; rb.linearDamping = value;
                rb.linearVelocity = Vector2.right * 6f;
                break;
            case Test.Friction:
                material.friction = value; rb.gravityScale = 1f;
                rb.position = new Vector2(0, .26f);
                MakeSurface(new Vector2(0, -.25f), new Vector2(40, .5f));
                rb.linearVelocity = Vector2.right * 6f;
                break;
            case Test.Bounce:
                material.bounciness = value; rb.gravityScale = 1f;
                rb.position = new Vector2(0, 3.25f);
                MakeSurface(new Vector2(0, -.25f), new Vector2(40, .5f));
                break;
            case Test.Tunneling:
                rb.position = new Vector2(-1, 0);
                rb.collisionDetectionMode = continuous ?
                    CollisionDetectionMode2D.Continuous : CollisionDetectionMode2D.Discrete;
                MakeSurface(Vector2.zero, new Vector2(.05f, 8f));
                rb.linearVelocity = Vector2.right * value;
                break;
        }
        start = rb.position;
    }

    void MakeSurface(Vector2 position, Vector2 size)
    {
        var surface = new GameObject("Trial surface");
        surface.transform.position = position;
        var col = surface.AddComponent<BoxCollider2D>();
        col.size = size;
        col.sharedMaterial = material;
    }

    void FixedUpdate()
    {
        if (done) return;
        float t = steps * Time.fixedDeltaTime;
        switch (test)
        {
            case Test.Mass:
                if (t >= .5f - .0001f)
                    Finish($"a = {rb.linearVelocity.x / t:F3} units/s^2");
                else rb.AddForce(Vector2.right * 8f, ForceMode2D.Force);
                break;
            case Test.Gravity:
                if (hit) Finish($"fall time = {hitStep * Time.fixedDeltaTime:F3} s");
                else if (t >= 5f) Finish("no contact within 5 s");
                break;
            case Test.Damping:
            case Test.Friction:
                if (t >= 1f - .0001f)
                    Finish($"dx = {rb.position.x - start.x:F3} units; " +
                           $"vx = {rb.linearVelocity.x:F3} units/s");
                break;
            case Test.Bounce:
                if (hit)
                    Finish($"post-contact vy = {rb.linearVelocity.y:F3} units/s");
                else if (t >= 5f) Finish("no contact within 5 s");
                break;
            case Test.Tunneling:
                if (hit) Finish("HIT: contact detected");
                else if (rb.position.x > .30f) Finish("MISS: crossed wall without contact");
                else if (t >= 1f) Finish("INCONCLUSIVE: did not cross wall");
                break;
        }
        steps++;
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (!hit) { hit = true; hitStep = steps; }
    }

    void Finish(string result)
    {
        done = true;
        Debug.Log($"[Probe] {test}, value={value}, continuous={continuous}, " + result);
        rb.linearVelocity = Vector2.zero;
        rb.simulated = false;
    }
}
