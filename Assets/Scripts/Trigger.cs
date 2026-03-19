using UnityEngine;

public class Trigger : MonoBehaviour
{
    public GameObject popupUI;
    public float popupDuration = 2f;
    public CableTracker cableTracker;

    public Collider col;

    private void Start()
    {
        if (popupUI != null)
        {
            popupUI.SetActive(false);
        }

        UpdateBarrierState();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Player")) return;

        if (cableTracker != null && !cableTracker.cableCollected)
        {
            // Cable NOT collected, show popup
            if (popupUI != null)
            {
                popupUI.SetActive(true);
            }
        }
        else
        {
            col.isTrigger = true;
        }
    }

    private void HidePopup()
    {
        if (popupUI != null)
        {
            popupUI.SetActive(false);
        }
    }

    public void UpdateBarrierState()
    {
        if (cableTracker != null && cableTracker.cableCollected && col != null)
        {
            col.isTrigger = true; // Allow passage after pickup
        }
        else if (col != null)
        {
            col.isTrigger = false; // Block passage before pickup
        }
    }
}
