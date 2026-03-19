using UnityEngine;

public class CursorLocker : MonoBehaviour
{
    [Header("Settings")]
    public bool unlockOnEscape = true;
    public bool uiIsOpen = false; 
    bool stuckUnlock = false;

    void Start()
    {
        LockCursor();
    }

    void Update()
    {
        if (uiIsOpen) return; 

        // Left click to lock
        if (Input.GetMouseButtonDown(0) && !stuckUnlock)
        {
            LockCursor();
        }

        // Escape to unlock
        if (unlockOnEscape && Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void jam(bool b)
    {
        stuckUnlock = b;
    }
}




/*


using UnityEngine;

public class CursorLocker : MonoBehaviour
{
    [Header("Settings")]
    public bool unlockOnEscape = true;
    bool stuckUnlock = false;
    void Start()
    {
        LockCursor();
    }

    void Update()
    {
        // Left click to lock
        if (Input.GetMouseButtonDown(0)&&!stuckUnlock)
        {
            LockCursor();
        }

        // Escape to unlock
        if (unlockOnEscape && Input.GetKeyDown(KeyCode.Escape))
        {
            UnlockCursor();
        }
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    public void jam(bool b)
    {
        stuckUnlock = b;
    }
}
*/