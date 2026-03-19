using UnityEngine;

public class CentralHubTrigger : MonoBehaviour
{
    public GameObject popupUI;
    public Collider col;
    public CursorLocker cLock;

    private static bool hasShownThisSession = false;

    private void Start()
    {
        if (popupUI != null)
            popupUI.SetActive(false);

        if (col != null)
            col.isTrigger = true;
    }

    private void Update()
    {
        if (popupUI != null && popupUI.activeInHierarchy && Input.GetKeyDown(KeyCode.Return))
        {
            ClosePopup();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (col == null || !other.CompareTag("Player")) return;

        if (popupUI != null && !hasShownThisSession)
        {
            cLock.UnlockCursor();
            cLock.jam(true);
            popupUI.SetActive(true);
            hasShownThisSession = true; 
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (col == null || !other.CompareTag("Player")) return;

        if (popupUI != null)
        {
            popupUI.SetActive(false);
            cLock.LockCursor();
        }
    }

    public void ClosePopup()
    {
        if (popupUI != null)
            popupUI.SetActive(false);

        if (cLock != null)
        {
            cLock.LockCursor();
            cLock.jam(false);
        }
    }
}
