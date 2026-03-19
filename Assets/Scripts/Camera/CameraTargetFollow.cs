using UnityEngine;

public class CameraTargetFollow : MonoBehaviour
{
    public Transform player;           // The player to follow
    public Vector3 offset = new Vector3(0, 1.0f, 0);  // Default vertical offset

    private Quaternion accumulatedRotation = Quaternion.identity;

    void LateUpdate()
    {
        transform.position = player.position + accumulatedRotation * offset;
    }

    /// <summary>
    /// Apply a rotation to the offset when gravity changes.
    /// </summary>
    /// <param name="rotation">The rotation that aligns old gravity to new gravity.</param>
    public void ApplyGravityRotation(Quaternion rotation)
    {
        accumulatedRotation = rotation * accumulatedRotation;
    }
}
