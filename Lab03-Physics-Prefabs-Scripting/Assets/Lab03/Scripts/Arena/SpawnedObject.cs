using UnityEngine;

/// <summary>
/// Added to every object the spawner releases: counts its lifetime and shrinks it away when it is recycled.
/// </summary>
public class SpawnedObject : MonoBehaviour
{
    public float lifetime = 24f;

    float _age, _dying = -1f;
    Vector3 _scale;

    void Start()
    {
        _scale = transform.localScale;
    }

    void Update()
    {
        _age += Time.deltaTime;
        if (_dying < 0f && _age > lifetime) Despawn();
        if (_dying >= 0f)
        {
            _dying += Time.deltaTime * 2.5f;
            transform.localScale = Vector3.Lerp(_scale, Vector3.zero, _dying);
            if (_dying >= 1f) Destroy(gameObject);
        }
        if (transform.position.y < -20f) Destroy(gameObject);
    }

    public void Despawn()
    {
        if (_dying >= 0f) return;
        if (_scale == Vector3.zero) _scale = transform.localScale;
        _dying = 0f;
    }
}
