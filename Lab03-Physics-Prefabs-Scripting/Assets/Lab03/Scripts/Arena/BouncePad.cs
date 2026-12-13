using UnityEngine;

/// <summary>
/// Visual feedback for the trampoline pads. The bounce itself comes purely from the pad's PhysicsMaterial
/// (bounciness 1, bounce combine = Maximum); this script only flashes the pad's emission and squashes it
/// a little in OnCollisionEnter so every impact is visible.
/// </summary>
[RequireComponent(typeof(Renderer))]
public class BouncePad : MonoBehaviour
{
    [ColorUsage(false, true)] public Color flashColour = new Color(4f, 0.6f, 2.4f);
    public float squash = 0.35f;

    Renderer _renderer;
    MaterialPropertyBlock _mpb;
    Vector3 _scale;
    float _flash;
    static readonly int EmissionId = Shader.PropertyToID("_EmissionColor");

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        _mpb = new MaterialPropertyBlock();
        _scale = transform.localScale;
    }

    void OnCollisionEnter(Collision c)
    {
        _flash = Mathf.Clamp01(c.relativeVelocity.magnitude / 8f) + 0.3f;
    }

    void Update()
    {
        if (_flash <= 0f) return;
        _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 2.5f);
        _renderer.GetPropertyBlock(_mpb);
        _mpb.SetColor(EmissionId, flashColour * _flash);
        _renderer.SetPropertyBlock(_mpb);
        transform.localScale = new Vector3(_scale.x * (1f + 0.08f * _flash), _scale.y * (1f - squash * _flash), _scale.z * (1f + 0.08f * _flash));
    }
}
