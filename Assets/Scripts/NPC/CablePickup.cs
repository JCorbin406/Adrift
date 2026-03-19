using UnityEngine;

public class CablePickup : MonoBehaviour
{
    public AudioClip pickupSound;
    private bool collected = false;

    public CableTracker cableTracker;
    public Trigger barrierTrigger;  // Reference to the barrier script

    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            if (cableTracker != null)
            {
                cableTracker.cableCollected = true;
            }

            if (barrierTrigger != null)
            {
                barrierTrigger.UpdateBarrierState();
            }

            if (pickupSound)
            {
                AudioSource.PlayClipAtPoint(pickupSound, transform.position);
            }

            Destroy(gameObject);
        }
    }
}