using UnityEngine;
using UnityEngine.SceneManagement;

public class DebugTeleport : MonoBehaviour
{
    [Header("Debug Settings")]
    public KeyCode returnKey = KeyCode.H;
    public string hubSceneName = "Central Hub";         // Set this to your hub scene name
    public string returnSpawnName = "DefaultSpawn"; // Spawn point in the hub scene

    void Update()
    {
        if (Input.GetKeyDown(returnKey))
        {
            Debug.Log("[DebugTeleport] Returning to Hub Scene.");
            PlayerSpawnManager.spawnPoint = returnSpawnName;
            SceneManager.LoadScene(hubSceneName);
        }
    }
}
