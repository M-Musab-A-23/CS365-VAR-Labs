using UnityEngine;

/// <summary>
/// Lab 03 - Task 11: runtime physics interactions.
/// Gets the Rigidbody in Start(), launches the ball forward with an impulse and keeps pushing it while
/// F is held. Forces are applied in FixedUpdate() so they stay in step with the physics engine, and
/// OnCollisionEnter() reports every collision the ball makes.
/// </summary>
public class MyPhysicsScript : MonoBehaviour
{
    public float force = 10f;
    public float launchImpulse = 4f;
    public KeyCode pushKey = KeyCode.F;

    private Rigidbody rb;
    bool _push;

    void Start()
    {
        // Get the Rigidbody component attached to this GameObject.
        rb = GetComponent<Rigidbody>();
        rb.AddForce(Vector3.forward * launchImpulse, ForceMode.Impulse);
        Debug.Log($"[MyPhysicsScript] {name}: Rigidbody found (mass {rb.mass} kg) - launched forward with an impulse of {launchImpulse} N·s");
    }

    void Update()
    {
        // input is read every frame in Update()...
        _push = Input.GetKey(pushKey);
    }

    void FixedUpdate()
    {
        // ...but the force itself is applied on the physics step.
        // Example from the lab manual: rb.AddForce(Vector3.forward * 10);
        if (_push) rb.AddForce(Vector3.forward * force);
    }

    void OnCollisionEnter(Collision collision)
    {
        Debug.Log($"[MyPhysicsScript] OnCollisionEnter: {name} hit '{collision.gameObject.name}' at {collision.relativeVelocity.magnitude:F2} m/s");
    }
}
