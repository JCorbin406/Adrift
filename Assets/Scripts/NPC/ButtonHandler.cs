using UnityEngine;

public class ButtonHandler : MonoBehaviour
{
    public GameObject infoPanel;
    public CursorLocker cLock;
    void Update()
    {
        if (infoPanel.activeInHierarchy)
        {
            cLock.jam(true);
            cLock.UnlockCursor();
            if (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0) || Input.touchCount > 0) {
                ClosePopup();
            }
        }
    }

    public void ClosePopup()
    {
        cLock.jam(false);
        cLock.LockCursor();
        infoPanel.SetActive(false);
    }
}
