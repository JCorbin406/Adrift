using UnityEngine;

public class HealthCollectible : MonoBehaviour
{
    public float healthAmount = 20f;

    public HealthBar healthBar;
    public CollectableTrackerScript Tracker;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerManager playerManager = other.GetComponent<PlayerManager>();

            if (playerManager != null)
            {
                playerManager.PlayerHealthPack(healthAmount);

                if (playerManager.playerHealthBar != null)
                {
                    playerManager.playerHealthBar.updateHealthBar(playerManager.currentHealth, playerManager.maxHealth);
                }

                if (Tracker != null)
                {
                    Tracker.collected();
                }

                Destroy(gameObject);
            }
        }
    }
}
