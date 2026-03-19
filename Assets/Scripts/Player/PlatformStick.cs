using Unity.Cinemachine;
using UnityEngine;

public class PlatformStick : MonoBehaviour
{
    // Optional: restrict to specific tags (e.g., Player)
    public string stickTag = "Player";

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(stickTag))
        {
            collision.transform.SetParent(transform);
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag(stickTag))
        {
            collision.transform.SetParent(null);
        }
    }
}
