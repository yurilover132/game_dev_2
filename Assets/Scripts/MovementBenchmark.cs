using UnityEngine;

// Attach to Player in an EMPTY test scene; enable SpaceMovement.benchmark.
// Standard schedule: right 1 s, release 1 s, right 1 s, left 1 s.
[DefaultExecutionOrder(-100)]
[RequireComponent(typeof(SpaceMovement))]
public class MovementBenchmark : MonoBehaviour
{
    SpaceMovement mover;
    Rigidbody2D rb;
    int tick, perSecond;
    float startX, stopX;
    float reach = -1f, stop = -1f, reversal = -1f, peak;
    bool finished;
    void Start()
    {
        mover = GetComponent<SpaceMovement>();
        rb = GetComponent<Rigidbody2D>();
        perSecond = Mathf.RoundToInt(1f / Time.fixedDeltaTime);
        startX = rb.position.x;
        mover.benchmark = true;
    }
    void FixedUpdate()
    {
        if (finished) return;
        float dt = Time.fixedDeltaTime;
        float vx = rb.linearVelocity.x;
        peak = Mathf.Max(peak, rb.linearVelocity.magnitude);
        if (tick <= perSecond && reach < 0 && vx >= .95f * mover.maxSpeed)
            reach = tick * dt;
        if (tick == perSecond) stopX = rb.position.x;
        if (tick >= perSecond && tick <= 2 * perSecond &&
            stop < 0 && Mathf.Abs(vx) <= .1f)
            stop = (tick - perSecond) * dt;
        if (tick == 2 * perSecond)
            Debug.Log($"[Benchmark] stop distance over 1 s = {rb.position.x-stopX:F3}");
        if (tick >= 3 * perSecond && reversal < 0 && vx <= -.95f * mover.maxSpeed)
            reversal = (tick - 3 * perSecond) * dt;
        if (tick >= 4 * perSecond)
        {
            Debug.Log($"[Benchmark] {mover.mode}: t95={reach:F3}, " +
                      $"stopTime={stop:F3}, reverse95={reversal:F3}, peak={peak:F3}, " +
                      $"initialX={startX:F3} (-1 = not reached)");
            mover.benchmarkInput = Vector2.zero;
            finished = true;
            return;
        }
        mover.benchmarkInput = tick < perSecond ? Vector2.right :
            tick < 2 * perSecond ? Vector2.zero :
            tick < 3 * perSecond ? Vector2.right : Vector2.left;
        tick++;
    }
}
