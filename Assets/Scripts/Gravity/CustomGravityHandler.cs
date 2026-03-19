using UnityEngine;

/// <summary>
/// Applies gravity to an object based on a specified local gravity frame.
/// The gravity direction is determined by the frame's "down" direction.
/// </summary>
[RequireComponent(typeof(Rigidbody))]
public class CustomGravityHandler : MonoBehaviour
{
    [Header("Gravity Settings")]
    public Transform gravityFrame;         // Empty GameObject whose 'down' is gravity
    public float gravityStrength = 9.81f;  // Magnitude of gravity force

    private Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();

        if (gravityFrame == null)
        {
            Debug.LogWarning($"[CustomGravityHandler] No gravity frame assigned to '{gameObject.name}'. Disabling component.");
            enabled = false;
        }
    }

    void FixedUpdate()
    {
        ApplyCustomGravity();
    }

    private void ApplyCustomGravity()
    {
        Vector3 gravityDirection = -gravityFrame.transform.up;
        rb.AddForce(gravityDirection * gravityStrength, ForceMode.Acceleration);
    }
}
