using UnityEngine;

public class TerminalManager : MonoBehaviour
{
    public int totalScreens = 4;
    private int screensFixed = 0;
    public CursorLocker cLock;
    public DoorTrigger door;
    public GameObject successPopup; // the UI popup object
    void Start()
    {
        successPopup.SetActive(false);
    }
    public void ScreenClicked()
    {
        screensFixed++;
        if (screensFixed >= totalScreens)
        {
            ShowSuccessPopup();
        }
    }

    void ShowSuccessPopup()
    {
        cLock.UnlockCursor();
        cLock.jam(true);
        successPopup.SetActive(true);
        door.setLock(true);
        door.remoteOpen();
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetMouseButtonDown(0) || Input.touchCount > 0)
        {
            cLock.jam(false);
            cLock.LockCursor();
            successPopup.SetActive(false);
        }
    }
}
