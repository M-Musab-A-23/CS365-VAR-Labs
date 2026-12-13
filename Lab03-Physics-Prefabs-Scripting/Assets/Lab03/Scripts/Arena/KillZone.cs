using UnityEngine;

/// <summary>
/// A large trigger volume under the arena. Anything that falls out of the arena enters it and is removed
/// (OnTriggerEnter is the physics trigger event from the lab manual).
/// </summary>
[RequireComponent(typeof(BoxCollider))]
public class KillZone : MonoBehaviour
{
    void Reset()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        GameObject target = other.attachedRigidbody != null ? other.attachedRigidbody.gameObject : other.gameObject;
        if (target.GetComponent<MorphCoreController>() != null) return;
        Debug.Log($"[KillZone] OnTriggerEnter(): '{target.name}' fell out of the arena and was removed");
        Destroy(target);
    }
}
