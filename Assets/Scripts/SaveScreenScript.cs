using UnityEngine;

public class SaveScreenScript : MonoBehaviour
{
    public bool isOn = false;
    public GameObject mainCanvas;
    public CursorLocker CursorManager;
    public GameObject SettingsMenu;
    public GameObject baseScreen;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            toggleScreen();
        }
    }

    public void toggleScreen()
    {
        if (isOn)
        {
            Time.timeScale = 1.0f;
            //mainCanvas.GetComponent<Canvas>().enabled=false;
            baseScreen.SetActive(false);
            SettingsMenu.SetActive(false);
            CursorManager.jam(false);
            CursorManager.LockCursor();
            isOn = false;
        }else
        {
            Time.timeScale = 0.0f;
            mainCanvas.GetComponent<Canvas>().enabled = true;
            baseScreen.SetActive(true);
            //SettingsMenu.SetActive(true);
            CursorManager.UnlockCursor();
            CursorManager.jam(true);
            isOn = true;
        }
    }
     public void turnOnSettings()
    {
        //mainCanvas.GetComponent<Canvas>().enabled = false;
        
        SettingsMenu.SetActive(true);
        //Debug.Log("Called");
        isOn = true;
    }
    public void turnOffSettings()
    {
        mainCanvas.GetComponent<Canvas>().enabled = true;
        SettingsMenu.SetActive(false);
        isOn = true;
    }
}
