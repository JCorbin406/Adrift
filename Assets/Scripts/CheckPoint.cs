using UnityEngine;


[AddComponentMenu("Respawn/Checkpoint")]
public class Checkpoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Only the player can trigger a checkpoint
        if (!other.CompareTag("Player")) return;

        // Remember this checkpoint’s name
        PlayerSpawnManager.spawnPoint = name;
        Debug.Log($"Checkpoint set → {name}");
    }
}
