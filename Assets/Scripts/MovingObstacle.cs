using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingObstacle : MonoBehaviour
{
    public Vector2 axis = Vector2.up;
    public float amplitude = 1.5f;
    public float period = 3f;
    Rigidbody2D rb;
    Vector2 origin;
    float elapsed;
    void Start() { rb = GetComponent<Rigidbody2D>(); origin = rb.position; }
    void FixedUpdate()
    {
        elapsed += Time.fixedDeltaTime;
        rb.MovePosition(origin + axis.normalized * amplitude *
                        Mathf.Sin(2f * Mathf.PI * elapsed / Mathf.Max(.1f, period)));
    }
}
