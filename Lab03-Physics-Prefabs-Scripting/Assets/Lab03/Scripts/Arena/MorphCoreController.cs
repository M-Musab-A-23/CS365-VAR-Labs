using UnityEngine;

/// <summary>
/// Lab 03 - Lab Task: a GameObject whose behaviour is completely controlled by this script.
///
/// Lifecycle: Awake(), OnEnable(), Start(), FixedUpdate(), Update() and LateUpdate() each print a distinct
/// message, so the Console shows Unity's initialization and per-frame execution order.
///
/// While the scene runs the script keeps changing the object's
///   position  - follows a figure-eight patrol path (Rigidbody.MovePosition in FixedUpdate)
///   rotation  - spins and tilts (Rigidbody.MoveRotation)
///   scale     - pulses (transform.localScale)
///   colour    - cycles through the hue wheel (material _BaseColor / _EmissionColor and a child glow light)
///   collider  - swaps its PhysicsMaterial and turns into a trigger ("ghost") and back
///   Rigidbody - switches between kinematic patrol and a dynamic drop (isKinematic, useGravity, mass, damping)
/// by cycling through four modes: PATROL -> GHOST -> DROP -> RECOVER -> PATROL ...
///
/// Keys: M next mode, C new colour, T toggle ghost, G toggle gravity, [ / ] scale; click the core to make it hop.
/// </summary>
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider), typeof(MeshRenderer))]
public class MorphCoreController : MonoBehaviour
{
    public enum Mode { Patrol, Ghost, Drop, Recover }

    [Header("Patrol path (position and rotation)")]
    public Vector3 pathCentre = new Vector3(8.5f, 1.7f, -6.5f);
    public float pathRadiusX = 3.4f;
    public float pathRadiusZ = 2.6f;
    public float patrolSpeed = 0.75f;      // radians per second along the path
    public float spinSpeed = 90f;          // degrees per second around Y
    public float tiltAngle = 18f;

    [Header("Scale pulse")]
    public float baseScale = 1.1f;
    public float pulseAmount = 0.3f;
    public float pulseSpeed = 2.4f;

    [Header("Colour cycle")]
    public float hueSpeed = 0.1f;
    public float emissionStrength = 3f;
    public Light glowLight;

    [Header("Mode timing (seconds)")]
    public bool autoCycle = true;
    public float patrolTime = 6f;
    public float ghostTime = 3f;
    public float dropTime = 4.5f;
    public float recoverTime = 1.5f;

    [Header("Collider / Rigidbody settings per mode")]
    public PhysicsMaterial solidMaterial;
    public PhysicsMaterial bouncyMaterial;
    public Material ghostMaterial;
    public float patrolMass = 5f;
    public float dropMass = 12f;
    public float dropLinearDamping = 0.05f;
    public float dropAngularDamping = 0.4f;
    public float hopImpulse = 55f;

    [Header("Console")]
    public float logInterval = 4f;

    // --- read by the HUD ---
    public Mode CurrentMode { get { return _mode; } }
    public Color CurrentColour { get { return _colour; } }
    public Rigidbody Body { get { return _rb; } }
    public BoxCollider Box { get { return _box; } }
    public float ModeTimeLeft { get { return Mathf.Max(0f, ModeDuration(_mode) - _modeTimer); } }

    Rigidbody _rb;
    BoxCollider _box;
    MeshRenderer _renderer;
    Material _solidInstance, _ghostInstance;
    Mode _mode;
    float _modeTimer, _phase, _spin, _hue, _scaleBias = 1f;
    Color _colour;
    Vector3 _recoverFromPos;
    Quaternion _recoverFromRot;
    bool _firstUpdate = true, _firstLateUpdate = true, _firstFixed = true;
    float _nextUpdateLog, _nextLateLog, _nextHitLog;

    // ------------------------------------------------------------------ initialization
    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _box = GetComponent<BoxCollider>();
        _renderer = GetComponent<MeshRenderer>();
        _solidInstance = new Material(_renderer.sharedMaterial) { name = _renderer.sharedMaterial.name + " (runtime)" };
        if (ghostMaterial != null) _ghostInstance = new Material(ghostMaterial) { name = ghostMaterial.name + " (runtime)" };
        _renderer.sharedMaterial = _solidInstance;
        Debug.Log("[MorphCore] 1. Awake(): cached Rigidbody, BoxCollider, MeshRenderer and glow Light, created runtime material instances (called once, before any Start)");
    }

    void OnEnable()
    {
        Debug.Log("[MorphCore] 2. OnEnable(): behaviour enabled");
    }

    void Start()
    {
        _hue = 0.55f;
        _phase = 0f;
        _rb.position = PathPoint(_phase);
        transform.position = _rb.position;
        Debug.Log($"[MorphCore] 3. Start(): initial state set at {transform.position:F2}, starting in PATROL mode (runs after every Awake, before the first Update)");
        EnterMode(Mode.Patrol);
    }

    // ------------------------------------------------------------------ per frame
    void Update()
    {
        if (_firstUpdate)
        {
            _firstUpdate = false;
            Debug.Log($"[MorphCore] 4. Update(): first frame #{Time.frameCount} - scale, colour and mode timers are updated every frame");
            _nextUpdateLog = Time.time + logInterval;
        }
        else if (Time.time >= _nextUpdateLog)
        {
            _nextUpdateLog = Time.time + logInterval;
            Debug.Log($"[MorphCore] Update() frame {Time.frameCount}: mode={_mode} pos={transform.position:F2} scale={transform.localScale.x:F2} colour=#{ColorUtility.ToHtmlStringRGB(_colour)} kinematic={_rb.isKinematic} trigger={_box.isTrigger}");
        }

        HandleInput();

        // mode timer
        _modeTimer += Time.deltaTime;
        if (autoCycle && _modeTimer >= ModeDuration(_mode)) EnterMode(Next(_mode));

        // scale: continuous pulse (the BoxCollider scales with the Transform)
        float s = baseScale * _scaleBias * (1f + pulseAmount * Mathf.Sin(Time.time * pulseSpeed));
        transform.localScale = new Vector3(s, s, s);

        // colour: hue cycle on the material instance + emission
        _hue = Mathf.Repeat(_hue + hueSpeed * Time.deltaTime, 1f);
        _colour = Color.HSVToRGB(_hue, 0.85f, 1f);
        Material m = _renderer.sharedMaterial;
        if (_mode == Mode.Ghost)
        {
            Color g = _colour; g.a = 0.35f;
            m.SetColor("_BaseColor", g);
        }
        else m.SetColor("_BaseColor", _colour);
        m.SetColor("_EmissionColor", _colour * emissionStrength * (0.6f + 0.4f * Mathf.Sin(Time.time * pulseSpeed * 2f)));
    }

    void FixedUpdate()
    {
        if (_firstFixed)
        {
            _firstFixed = false;
            Debug.Log($"[MorphCore] FixedUpdate(): first physics step (Time.fixedDeltaTime = {Time.fixedDeltaTime:F2} s) - kinematic movement is applied here");
        }

        _spin += spinSpeed * Time.fixedDeltaTime;
        if (_mode == Mode.Patrol || _mode == Mode.Ghost)
        {
            // position + rotation along the path (a kinematic body pushes the dynamic objects it touches)
            _phase += patrolSpeed * Time.fixedDeltaTime;
            _rb.MovePosition(PathPoint(_phase));
            _rb.MoveRotation(PathRotation(_phase));
        }
        else if (_mode == Mode.Recover)
        {
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_modeTimer / recoverTime));
            _rb.MovePosition(Vector3.Lerp(_recoverFromPos, PathPoint(_phase), t));
            _rb.MoveRotation(Quaternion.Slerp(_recoverFromRot, PathRotation(_phase), t));
        }
        // Mode.Drop: the physics engine is in control (gravity, collisions, bounciness)
    }

    void LateUpdate()
    {
        // runs after every Update(): the glow light follows the final pose and colour of this frame
        if (glowLight != null)
        {
            glowLight.color = _colour;
            glowLight.intensity = 6f + 4f * Mathf.Sin(Time.time * pulseSpeed);
            glowLight.range = 4.5f * transform.localScale.x;
        }
        if (_firstLateUpdate)
        {
            _firstLateUpdate = false;
            Debug.Log($"[MorphCore] 5. LateUpdate(): first frame #{Time.frameCount} - runs after all Update() calls; the glow light copies the core's final colour here");
            _nextLateLog = Time.time + logInterval;
        }
        else if (Time.time >= _nextLateLog)
        {
            _nextLateLog = Time.time + logInterval;
            Debug.Log($"[MorphCore] LateUpdate() frame {Time.frameCount}: glow light colour #{ColorUtility.ToHtmlStringRGB(_colour)}, range {(glowLight ? glowLight.range : 0f):F1} m");
        }
    }

    // ------------------------------------------------------------------ modes
    float ModeDuration(Mode m)
    {
        switch (m)
        {
            case Mode.Patrol: return patrolTime;
            case Mode.Ghost: return ghostTime;
            case Mode.Drop: return dropTime;
            default: return recoverTime;
        }
    }

    static Mode Next(Mode m) { return (Mode)(((int)m + 1) % 4); }

    public void EnterMode(Mode m)
    {
        _mode = m;
        _modeTimer = 0f;
        switch (m)
        {
            case Mode.Patrol:
                _rb.isKinematic = true;
                _rb.useGravity = false;
                _rb.mass = patrolMass;
                _box.isTrigger = false;
                _box.sharedMaterial = solidMaterial;
                _renderer.sharedMaterial = _solidInstance;
                Debug.Log($"[MorphCore] mode -> PATROL: Rigidbody.isKinematic = true, useGravity = false, mass = {patrolMass}; collider solid with '{(solidMaterial ? solidMaterial.name : "none")}' - it now pushes anything in its way");
                break;
            case Mode.Ghost:
                _box.isTrigger = true;
                if (_ghostInstance != null) _renderer.sharedMaterial = _ghostInstance;
                Debug.Log("[MorphCore] mode -> GHOST: BoxCollider.isTrigger = true and a transparent material - objects pass through and fire OnTriggerEnter()");
                break;
            case Mode.Drop:
                _box.isTrigger = false;
                _box.sharedMaterial = bouncyMaterial;
                _renderer.sharedMaterial = _solidInstance;
                _rb.isKinematic = false;
                _rb.useGravity = true;
                _rb.mass = dropMass;
                _rb.linearDamping = dropLinearDamping;
                _rb.angularDamping = dropAngularDamping;
                _rb.linearVelocity = Vector3.zero;
                _rb.AddForce(Vector3.up * hopImpulse + Random.insideUnitSphere * 12f, ForceMode.Impulse);
                _rb.AddTorque(Random.onUnitSphere * 25f, ForceMode.Impulse);
                Debug.Log($"[MorphCore] mode -> DROP: isKinematic = false, useGravity = true, mass = {dropMass}, linearDamping = {dropLinearDamping}, angularDamping = {dropAngularDamping}, collider material = '{(bouncyMaterial ? bouncyMaterial.name : "none")}' + upward impulse");
                break;
            case Mode.Recover:
                _recoverFromPos = _rb.position;
                _recoverFromRot = _rb.rotation;
                _rb.linearVelocity = Vector3.zero;
                _rb.angularVelocity = Vector3.zero;
                _rb.isKinematic = true;
                _rb.useGravity = false;
                Debug.Log("[MorphCore] mode -> RECOVER: isKinematic = true again, gliding back onto the patrol path");
                break;
        }
    }

    Vector3 PathPoint(float phase)
    {
        // figure-eight (lemniscate-like) path with a gentle vertical wave
        return pathCentre + new Vector3(Mathf.Sin(phase) * pathRadiusX,
                                        0.35f * Mathf.Sin(phase * 2f),
                                        Mathf.Sin(phase * 2f) * 0.5f * pathRadiusZ * 1.6f);
    }

    Quaternion PathRotation(float phase)
    {
        return Quaternion.Euler(tiltAngle * Mathf.Sin(phase * 1.3f), _spin, tiltAngle * Mathf.Cos(phase));
    }

    // ------------------------------------------------------------------ user input
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.M)) { Debug.Log("[MorphCore] GetKeyDown(M): next mode"); EnterMode(Next(_mode)); }
        if (Input.GetKeyDown(KeyCode.C)) { _hue = Random.value; Debug.Log("[MorphCore] GetKeyDown(C): random colour"); }
        if (Input.GetKeyDown(KeyCode.T)) EnterMode(_mode == Mode.Ghost ? Mode.Patrol : Mode.Ghost);
        if (Input.GetKeyDown(KeyCode.G) && !_rb.isKinematic)
        {
            _rb.useGravity = !_rb.useGravity;
            Debug.Log($"[MorphCore] GetKeyDown(G): useGravity = {_rb.useGravity}");
        }
        if (Input.GetKey(KeyCode.RightBracket)) _scaleBias = Mathf.Min(_scaleBias + Time.deltaTime, 2.2f);
        if (Input.GetKey(KeyCode.LeftBracket)) _scaleBias = Mathf.Max(_scaleBias - Time.deltaTime, 0.4f);
    }

    void OnMouseDown()
    {
        Debug.Log("[MorphCore] OnMouseDown(): core clicked -> DROP with a hop");
        EnterMode(Mode.Drop);
    }

    // ------------------------------------------------------------------ physics events
    void OnCollisionEnter(Collision c)
    {
        if (Time.time < _nextHitLog) return;
        _nextHitLog = Time.time + 0.75f;
        Debug.Log($"[MorphCore] OnCollisionEnter(): hit '{c.gameObject.name}' at {c.relativeVelocity.magnitude:F1} m/s ({_mode})");
    }

    void OnTriggerEnter(Collider other)
    {
        if (Time.time < _nextHitLog) return;
        _nextHitLog = Time.time + 0.75f;
        Debug.Log($"[MorphCore] OnTriggerEnter(): ghosted through '{other.gameObject.name}'");
    }

    // ------------------------------------------------------------------ destruction
    void OnDisable()
    {
        Debug.Log("[MorphCore] OnDisable(): behaviour disabled");
    }

    void OnDestroy()
    {
        if (_solidInstance != null) Destroy(_solidInstance);
        if (_ghostInstance != null) Destroy(_ghostInstance);
        Debug.Log("[MorphCore] OnDestroy(): runtime materials released");
    }
}
