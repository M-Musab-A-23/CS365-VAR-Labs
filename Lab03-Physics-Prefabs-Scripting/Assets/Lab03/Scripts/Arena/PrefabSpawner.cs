using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Lab 03 - Lab Task: releases prefab instances from a designated spawn location (the hopper).
/// A random prefab (weighted) is instantiated at a random point inside the hopper mouth every
/// <see cref="interval"/> seconds. The objects then fall onto the three lanes (ice, rubber, bouncy),
/// collide with each other, the ramps and the props on the floor.
///   Space: release a burst     B: toggle automatic spawning     click the hopper: release one
/// Old objects are recycled once <see cref="maxAlive"/> is reached or their lifetime runs out.
/// </summary>
public class PrefabSpawner : MonoBehaviour
{
    [System.Serializable]
    public class Entry
    {
        public GameObject prefab;
        [Range(0f, 10f)] public float weight = 1f;
    }

    public Entry[] prefabs;
    public Vector3 areaSize = new Vector3(9f, 0.2f, 1f);
    public float interval = 0.6f;
    public bool autoSpawn = true;
    public int maxAlive = 55;
    public float lifetime = 24f;
    public int burstCount = 8;
    public KeyCode burstKey = KeyCode.Space;
    public KeyCode toggleKey = KeyCode.B;
    public Transform container;
    public Light spawnLight;

    public int Released { get; private set; }
    public int Alive { get { return _alive.Count; } }

    readonly List<GameObject> _alive = new List<GameObject>();
    float _timer, _lightBase, _flash;

    void Start()
    {
        if (spawnLight != null) _lightBase = spawnLight.intensity;
        Debug.Log($"[Spawner] Start(): releasing a random prefab every {interval:F2} s from '{name}' ({prefabs.Length} prefab types; Space = burst of {burstCount}, B = toggle)");
    }

    void Update()
    {
        _alive.RemoveAll(g => g == null);

        if (Input.GetKeyDown(burstKey))
        {
            for (int i = 0; i < burstCount; i++) Spawn();
            Debug.Log($"[Spawner] GetKeyDown(Space): burst of {burstCount} prefabs released (alive now {_alive.Count})");
        }
        if (Input.GetKeyDown(toggleKey))
        {
            autoSpawn = !autoSpawn;
            Debug.Log($"[Spawner] GetKeyDown(B): automatic spawning {(autoSpawn ? "ON" : "OFF")}");
        }

        if (autoSpawn)
        {
            _timer += Time.deltaTime;
            while (_timer >= interval)
            {
                _timer -= interval;
                Spawn();
            }
        }

        if (spawnLight != null)
        {
            _flash = Mathf.MoveTowards(_flash, 0f, Time.deltaTime * 4f);
            spawnLight.intensity = _lightBase * (1f + 2.5f * _flash);
        }
    }

    public GameObject Spawn()
    {
        if (prefabs == null || prefabs.Length == 0) return null;
        while (_alive.Count >= maxAlive && _alive.Count > 0)
        {
            GameObject oldest = _alive[0];
            _alive.RemoveAt(0);
            if (oldest != null)
            {
                var so = oldest.GetComponent<SpawnedObject>();
                if (so != null) so.Despawn(); else Destroy(oldest);
            }
        }

        GameObject prefab = PickWeighted();
        Vector3 offset = new Vector3(Random.Range(-0.5f, 0.5f) * areaSize.x, Random.Range(-0.5f, 0.5f) * areaSize.y, Random.Range(-0.5f, 0.5f) * areaSize.z);
        GameObject go = Instantiate(prefab, transform.position + offset, Random.rotation, container);
        Released++;
        go.name = prefab.name + " #" + Released;

        var spawned = go.GetComponent<SpawnedObject>();
        if (spawned == null) spawned = go.AddComponent<SpawnedObject>();
        spawned.lifetime = lifetime;

        var rb = go.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.linearVelocity = new Vector3(Random.Range(-0.4f, 0.4f), -1f, Random.Range(-0.6f, 0f));
            rb.angularVelocity = Random.insideUnitSphere * 2f;
        }
        _alive.Add(go);
        _flash = 1f;
        if (Released % 15 == 0) Debug.Log($"[Spawner] {Released} prefabs released so far, {_alive.Count} alive");
        return go;
    }

    GameObject PickWeighted()
    {
        float total = 0f;
        foreach (var e in prefabs) if (e.prefab != null) total += e.weight;
        float r = Random.value * total;
        foreach (var e in prefabs)
        {
            if (e.prefab == null) continue;
            r -= e.weight;
            if (r <= 0f) return e.prefab;
        }
        return prefabs[prefabs.Length - 1].prefab;
    }

    void OnMouseDown()
    {
        Spawn();
        Debug.Log("[Spawner] OnMouseDown(): hopper clicked -> one prefab released");
    }

    void OnDrawGizmos()
    {
        Gizmos.color = new Color(1f, 0.8f, 0.2f, 0.6f);
        Gizmos.DrawWireCube(transform.position, areaSize + new Vector3(0f, 0.05f, 0f));
    }
}
