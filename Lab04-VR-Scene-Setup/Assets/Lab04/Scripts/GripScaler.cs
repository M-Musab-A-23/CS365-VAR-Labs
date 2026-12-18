using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Lab 04 - Mini Task 3: a copy of TriggerColorChanger that reads the grip instead.
/// Uses XRI Right Interaction/Select Value (G in the XR Interaction Simulator) and scales the object
/// between 1x and 1.5x of its original size while the grip is held.
/// </summary>
public class GripScaler : MonoBehaviour
{
    // Assign XRI Right Interaction/Select Value in the Inspector
    public InputActionReference gripAction;
    public float releasedScale = 1f;
    public float pressedScale = 1.5f;

    private Vector3 baseScale;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void Update()
    {
        // 0 = grip released, 1 = grip fully pressed
        float gripValue = gripAction.action.ReadValue<float>();
        transform.localScale =
            baseScale * Mathf.Lerp(releasedScale, pressedScale, gripValue);
    }
}
