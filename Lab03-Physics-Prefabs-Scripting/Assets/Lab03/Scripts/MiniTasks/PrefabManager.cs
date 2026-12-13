using UnityEngine;

/// <summary>
/// Lab 03 - Task 12: instantiating a Prefab from a script.
/// Attached to an empty "container" GameObject. When the scene starts it instantiates the prefab at
/// spawnPosition (as in the lab manual) and then places one copy of each prefab variant beside it.
/// Every copy is parented to the container to keep the Hierarchy organised.
/// </summary>
public class PrefabManager : MonoBehaviour
{
    public GameObject prefabToInstantiate;
    public Vector3 spawnPosition;

    [Header("Also spawn each variant in a row")]
    public GameObject[] variants;
    public Vector3 variantSpacing = new Vector3(1.4f, 0f, 0f);

    void Start()
    {
        GameObject original = Instantiate(prefabToInstantiate, spawnPosition, Quaternion.identity);
        original.transform.SetParent(transform, true);

        for (int i = 0; i < variants.Length; i++)
        {
            if (variants[i] == null) continue;
            GameObject copy = Instantiate(variants[i], spawnPosition + variantSpacing * (i + 1), Quaternion.identity);
            copy.transform.SetParent(transform, true);
        }
        Debug.Log($"[PrefabManager] Instantiate(): '{prefabToInstantiate.name}' spawned at {spawnPosition} plus {variants.Length} prefab variant(s) beside it");
    }
}
