using UnityEngine;

/// <summary>
/// Lab 03 - Task 13 / Mini Task 2: reading user input with the Unity Input class.
///   Space          GetKeyDown (jump) / GetKey (held time) / GetKeyUp (release)
///   W A S D        GetKey - pushes the cube while held
///   Mouse          GetMouseButtonDown(0) changes colour, (1) grows the cube; OnMouseDown when the cube is clicked
///   "Jump"/"Fire1" GetButtonDown / GetButton - virtual buttons from the Input Manager (keyboard, mouse or gamepad)
///   R              GetKeyDown - reset
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class InputHandler : MonoBehaviour
{
    public float jumpImpulse = 5f;
    public float moveForce = 14f;
    public Color[] palette =
    {
        new Color(0.95f, 0.35f, 0.25f), new Color(0.25f, 0.75f, 0.95f), new Color(0.35f, 0.9f, 0.4f),
        new Color(0.95f, 0.8f, 0.2f), new Color(0.75f, 0.4f, 0.95f)
    };

    Rigidbody _rb;
    Renderer _renderer;
    Vector3 _startPos;
    Vector3 _startScale;
    Vector3 _moveDir;
    int _colour;
    float _spaceHeld, _nextHoldLog, _nextFireLog;

    void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
        _startPos = transform.position;
        _startScale = transform.localScale;
        Debug.Log("[Input] InputHandler ready: press Space, hold W/A/S/D, click the mouse, hold Left Ctrl (Fire1) or press R");
    }

    void Update()
    {
        // --- the lab's Mini Task: detect the Space key ---
        if (Input.GetKeyDown(KeyCode.Space))
        {
            // Code to execute when the Space key is pressed.
            Debug.Log("[Input] GetKeyDown(KeyCode.Space): Space pressed this frame -> jump!");
            _rb.AddForce(Vector3.up * jumpImpulse, ForceMode.Impulse);
            _spaceHeld = 0f;
        }
        if (Input.GetKey(KeyCode.Space)) _spaceHeld += Time.deltaTime;   // true on every frame while held
        if (Input.GetKeyUp(KeyCode.Space))
            Debug.Log($"[Input] GetKeyUp(KeyCode.Space): Space released after being held for {_spaceHeld:F2} s");

        // --- GetKey: continuous input while a key is held ---
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) dir.z += 1f;
        if (Input.GetKey(KeyCode.S)) dir.z -= 1f;
        if (Input.GetKey(KeyCode.A)) dir.x -= 1f;
        if (Input.GetKey(KeyCode.D)) dir.x += 1f;
        _moveDir = dir.normalized;
        if (dir != Vector3.zero && Time.time >= _nextHoldLog)
        {
            Debug.Log($"[Input] GetKey(W/A/S/D) held -> pushing the cube towards {_moveDir}");
            _nextHoldLog = Time.time + 0.5f;
        }

        // --- mouse buttons ---
        if (Input.GetMouseButtonDown(0))
        {
            _colour = (_colour + 1) % palette.Length;
            _renderer.material.color = palette[_colour];
            Debug.Log($"[Input] GetMouseButtonDown(0): left click at screen {(Vector2)Input.mousePosition} -> colour changed");
        }
        if (Input.GetMouseButtonUp(0)) Debug.Log("[Input] GetMouseButtonUp(0): left button released");
        if (Input.GetMouseButtonDown(1))
        {
            transform.localScale = Vector3.Min(transform.localScale * 1.2f, _startScale * 2.5f);
            Debug.Log("[Input] GetMouseButtonDown(1): right click -> cube grows by 20%");
        }

        // --- virtual buttons defined in Project Settings > Input Manager (work with a gamepad too) ---
        if (Input.GetButtonDown("Jump")) Debug.Log("[Input] GetButtonDown(\"Jump\"): the 'Jump' virtual button fired (Space / gamepad button 3)");
        if (Input.GetButton("Fire1") && Time.time >= _nextFireLog)
        {
            Debug.Log("[Input] GetButton(\"Fire1\"): 'Fire1' is held (Left Ctrl / left mouse / gamepad button 0)");
            _nextFireLog = Time.time + 0.5f;
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            _rb.linearVelocity = Vector3.zero;
            _rb.angularVelocity = Vector3.zero;
            _rb.position = _startPos;
            transform.SetPositionAndRotation(_startPos, Quaternion.identity);
            transform.localScale = _startScale;
            Debug.Log("[Input] GetKeyDown(KeyCode.R): cube reset");
        }
    }

    void FixedUpdate()
    {
        if (_moveDir != Vector3.zero) _rb.AddForce(_moveDir * moveForce);
    }

    void OnMouseDown()
    {
        Debug.Log("[Input] OnMouseDown(): the cube itself was clicked -> spin!");
        _rb.AddTorque(Random.onUnitSphere * 4f, ForceMode.Impulse);
    }
}
