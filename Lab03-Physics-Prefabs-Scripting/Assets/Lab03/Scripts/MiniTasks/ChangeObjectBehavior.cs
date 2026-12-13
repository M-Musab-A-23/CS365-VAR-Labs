using UnityEngine;

/// <summary>
/// Lab 03 - Task 9: changing a GameObject's behaviour with a script.
/// Position, rotation and scale are modified every frame in Update(), partly automatically and partly
/// in response to user input. All speeds are public so they can be tuned in the Inspector.
///   Arrow keys : move (transform.Translate)      Q / E : rotate      Z / X : shrink / grow
/// </summary>
public class ChangeObjectBehavior : MonoBehaviour
{
    [Header("Position (arrow keys, transform.Translate)")]
    public float moveSpeed = 3f;

    [Header("Idle bobbing (transform.position)")]
    public float bobHeight = 0.25f;
    public float bobSpeed = 2f;

    [Header("Rotation (Q / E)")]
    public bool autoSpin = true;
    public float autoSpinSpeed = 45f;
    public float rotationSpeed = 150f;

    [Header("Scale (Z / X)")]
    public float scaleSpeed = 0.8f;
    public float minScale = 0.4f;
    public float maxScale = 2.5f;

    float _baseY;

    void Start()
    {
        _baseY = transform.position.y;
    }

    void Update()
    {
        // 1) Position - move continuously while an arrow key is held
        Vector3 dir = Vector3.zero;
        if (Input.GetKey(KeyCode.LeftArrow)) dir.x -= 1f;
        if (Input.GetKey(KeyCode.RightArrow)) dir.x += 1f;
        if (Input.GetKey(KeyCode.UpArrow)) dir.z += 1f;
        if (Input.GetKey(KeyCode.DownArrow)) dir.z -= 1f;
        transform.Translate(dir.normalized * moveSpeed * Time.deltaTime, Space.World);

        // automatic bobbing: write transform.position directly
        Vector3 p = transform.position;
        p.y = _baseY + Mathf.Sin(Time.time * bobSpeed) * bobHeight;
        transform.position = p;

        // 2) Rotation - constant spin plus Q/E
        float spin = autoSpin ? autoSpinSpeed : 0f;
        if (Input.GetKey(KeyCode.Q)) spin -= rotationSpeed;
        if (Input.GetKey(KeyCode.E)) spin += rotationSpeed;
        transform.Rotate(0f, spin * Time.deltaTime, 0f, Space.World);

        // 3) Scale - Z shrinks, X grows
        float s = transform.localScale.x;
        if (Input.GetKey(KeyCode.X)) s += scaleSpeed * Time.deltaTime;
        if (Input.GetKey(KeyCode.Z)) s -= scaleSpeed * Time.deltaTime;
        s = Mathf.Clamp(s, minScale, maxScale);
        transform.localScale = new Vector3(s, s, s);
    }
}
