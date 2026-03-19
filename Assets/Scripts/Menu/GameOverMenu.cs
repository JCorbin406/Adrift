using UnityEngine;
using UnityEngine.UI;

public class GameOverMenu : MonoBehaviour
{
    [Header("Assign in prefab")]
    [SerializeField] private Button respawnButton;   // drag respawn BTN here
    [SerializeField] private Button quitButton;      // optional

    RespawnController respawner;

    // Called by RespawnController right after Instantiate()
    public void Init(RespawnController rc)
    {
        respawner = rc;

        if (respawnButton == null)
        {
            Debug.LogError("Respawn Button reference missing on GameOverMenu!");
            return;
        }
        respawnButton.onClick.AddListener(OnRespawnClicked);

        if (quitButton != null)
            quitButton.onClick.AddListener(OnQuitToMenu);
    }

    void OnRespawnClicked()
    {
        Debug.Log("Respawn button clicked → calling Respawn()");
        respawner.Respawn();
        Destroy(gameObject);       // close the menu
    }

    void OnQuitToMenu()
    {
        Time.timeScale = 1;
        UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
    }
}
