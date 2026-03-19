using UnityEngine;
using UnityEngine.SceneManagement;

public class ZoneDoor : MonoBehaviour
{
    [Tooltip("Name of the scene to load")]
    public string sceneToLoad;

    [Tooltip("Name of the spawn point to place the player at in the new scene")]
    public string spawnPointName;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Store the spawn point info to use after scene loads
            PlayerSpawnManager.spawnPoint = spawnPointName;
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}
