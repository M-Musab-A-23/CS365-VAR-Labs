using UnityEngine;

/// <summary>
/// Lab 03 - Task 8: printing a message to the Unity Editor Console.
/// Start() runs once when the game starts, so the message appears as soon as Play is pressed.
/// </summary>
public class MessagePrinter : MonoBehaviour
{
    void Start()
    {
        Debug.Log("Hello, Unity!");
    }
}
