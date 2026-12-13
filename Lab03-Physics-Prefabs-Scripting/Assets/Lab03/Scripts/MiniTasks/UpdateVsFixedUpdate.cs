using UnityEngine;

/// <summary>
/// Lab 03 - Task 10: Update() versus FixedUpdate().
/// updateMover is animated through its Transform in Update(), which runs once per rendered frame with a
/// variable Time.deltaTime. physicsMover is a Rigidbody pushed with AddForce() in FixedUpdate(), which
/// runs on the physics engine's fixed time step (Time.fixedDeltaTime = 0.02 s, i.e. 50 times a second).
/// Once per second the script reports how many times each function was called.
/// </summary>
public class UpdateVsFixedUpdate : MonoBehaviour
{
    public Transform updateMover;
    public Rigidbody physicsMover;

    [Header("Motion")]
    public float amplitude = 1.2f;
    public float frequency = 0.4f;
    public float springStrength = 30f;
    public float damping = 6f;

    [Header("Console report")]
    public int reportSeconds = 6;

    int _updates, _fixedUpdates, _reports;
    float _timer;
    Vector3 _updateStart, _physicsStart;

    void Start()
    {
        if (updateMover != null) _updateStart = updateMover.position;
        if (physicsMover != null) _physicsStart = physicsMover.position;
    }

    void Update()
    {
        _updates++;
        // non-physics animation: move the Transform directly, scaled by the frame time
        if (updateMover != null)
            updateMover.position = _updateStart + Vector3.right * Mathf.Sin(Time.time * frequency * 2f * Mathf.PI) * amplitude;

        _timer += Time.deltaTime;
        if (_timer >= 1f)
        {
            _timer -= 1f;
            if (_reports < reportSeconds)
            {
                _reports++;
                Debug.Log($"[Update vs FixedUpdate] second {_reports}: Update() ran {_updates} times (Time.deltaTime = {Time.deltaTime:F4} s), " +
                          $"FixedUpdate() ran {_fixedUpdates} times (Time.fixedDeltaTime = {Time.fixedDeltaTime:F2} s)");
            }
            _updates = 0;
            _fixedUpdates = 0;
        }
    }

    void FixedUpdate()
    {
        _fixedUpdates++;
        if (physicsMover == null) return;
        // physics: apply a spring force towards the moving target so the Rigidbody follows it
        Vector3 target = _physicsStart + Vector3.right * Mathf.Sin(Time.time * frequency * 2f * Mathf.PI) * amplitude;
        Vector3 offset = target - physicsMover.position;
        Vector3 v = physicsMover.linearVelocity;
        Vector3 force = new Vector3(offset.x * springStrength - v.x * damping, 0f, offset.z * springStrength - v.z * damping);
        physicsMover.AddForce(force, ForceMode.Acceleration);
    }
}
