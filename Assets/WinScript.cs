using UnityEngine;

public class WinScript : MonoBehaviour
{
    public GameObject WinScreen;
    public CursorLocker CLock;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter()
    {
        WinScreen.SetActive(true);
        CLock.UnlockCursor();
        CLock.jam(true);
    }
}
