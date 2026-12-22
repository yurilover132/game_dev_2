using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class SpaceMovement : MonoBehaviour
{
    public enum Mode { Direct, Force }
    public Mode mode;
    [Min(.1f)] public float maxSpeed = 6f;
    [Min(.1f)] public float acceleration = 12f;
    [Min(.1f)] public float deceleration = 15f;
    public bool benchmark;
    [HideInInspector] public Vector2 benchmarkInput;
    Rigidbody2D rb;
    Vector2 input;
    float recovery;
    public Vector2 Velocity => rb.linearVelocity;

    void Awake() { rb = GetComponent<Rigidbody2D>(); }
    void Update()
    {
        input = new Vector2(Input.GetAxisRaw("Horizontal"),
                            Input.GetAxisRaw("Vertical"));
    }

    void FixedUpdate()
    {
        if (recovery > 0f)
        {
            recovery -= Time.fixedDeltaTime;
            return;
        }
        Vector2 raw = benchmark ? benchmarkInput : input;
        // TODO 1: Limit the magnitude of raw to 1.
        Vector2 direction = raw;
        Vector2 target = direction * maxSpeed;
        if (mode == Mode.Direct)
        {
            // TODO 2: Assign target to the rigidbody velocity.
        }
        else
        {
            // TODO 3: Calculate the velocity change for this physics step,
            // using acceleration or deceleration; limit its magnitude.
            // TODO 4: Apply the corresponding continuous force (F = m*a).
        }
    }

    public void Knockback(Vector2 direction, float impulse, float duration)
    {
        recovery = Mathf.Max(0f, duration);
        rb.AddForce(direction.normalized * impulse, ForceMode2D.Impulse);
    }
}
