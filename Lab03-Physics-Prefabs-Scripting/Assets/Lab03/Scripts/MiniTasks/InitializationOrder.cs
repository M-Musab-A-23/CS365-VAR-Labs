using System.Collections;
using UnityEngine;

/// <summary>
/// Lab 03 - Task 7 / Mini Task 1: Unity's initialization functions.
/// Awake() runs first for every active object while the scene loads (even when this component is
/// disabled). OnEnable() follows whenever the component becomes enabled. Start() only runs after ALL
/// Awake() calls in the scene have finished, just before the object's first Update().
/// Each call prints a unique, numbered message so the execution order is visible in the Console.
/// </summary>
public class InitializationOrder : MonoBehaviour
{
    [Tooltip("Name printed in every message so the objects can be told apart in the Console.")]
    public string label = "Cube A";

    [Tooltip("Optional: a disabled InitializationOrder component that this object switches on after a delay.")]
    public InitializationOrder enableLater;
    public float enableDelay = 2f;

    static int _order;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOrder() { _order = 0; }

    void Awake()
    {
        _order++;
        Debug.Log($"#{_order} AWAKE  | {label}: Awake() called first while the scene loads - used to set up references (runs even if the script is disabled)");
    }

    void OnEnable()
    {
        _order++;
        Debug.Log($"#{_order} ONENABLE | {label}: OnEnable() called because the component became enabled");
    }

    void Start()
    {
        _order++;
        Debug.Log($"#{_order} START  | {label}: Start() called after every Awake() in the scene, just before the first Update()");
        if (enableLater != null) StartCoroutine(EnableAfterDelay());
    }

    IEnumerator EnableAfterDelay()
    {
        yield return new WaitForSeconds(enableDelay);
        Debug.Log($"{label}: enabling the script on '{enableLater.label}' now - its Awake() already ran at load time, so only OnEnable() and Start() follow");
        enableLater.enabled = true;
    }
}
