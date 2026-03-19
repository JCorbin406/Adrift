using UnityEngine;

[AddComponentMenu("Respawn/Kill Plane")]
public class KillPlane : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Only react to the player
        if (!other.CompareTag("Player")) return;

        // Ask the player's RespawnController to handle the death sequence
        RespawnController rc = other.GetComponent<RespawnController>();
        if (rc != null)
        {
            rc.Die();
        }
        else
        {
            Debug.LogWarning("KillPlane hit an object tagged Player but found no RespawnController component.");
        }
    }
}
