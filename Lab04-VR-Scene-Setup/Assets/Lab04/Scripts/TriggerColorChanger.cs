using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lab 04 - Section 10: blends the object's colour while the right controller trigger is pulled.
/// Reads XRI Right Interaction/Activate Value, a Value action that returns 0 (released) to 1 (fully pulled).
/// The Input Action Manager on the XR Origin already enables the action, so this script only reads it.
/// </summary>
public class TriggerColorChanger : MonoBehaviour
{
    // Assign XRI Right Interaction/Activate Value in the Inspector
    public InputActionReference triggerAction;
    public Color releasedColor = Color.white;
    public Color pressedColor = Color.red;

    private Renderer objectRenderer;

    void Awake()
    {
        objectRenderer = GetComponent<Renderer>();
    }

    void Update()
    {
        // 0 = trigger released, 1 = trigger fully pulled
        float triggerValue = triggerAction.action.ReadValue<float>();
        objectRenderer.material.color =
            Color.Lerp(releasedColor, pressedColor, triggerValue);
    }
}
