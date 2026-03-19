using UnityEngine;

public class ScreenClick : MonoBehaviour
{
    private FlickerScreen flickerScreen;
    public TerminalManager terminalManager;

    private bool isClicked = false;

    public CableTracker cableTracker;

    void Start()
    {
        flickerScreen = GetComponent<FlickerScreen>();
    }

    private void OnMouseDown()
    {
        // Check if the cable has been collected
        if (cableTracker != null && !cableTracker.cableCollected)
        {
            return;
        }

        if (!isClicked)
        {
            Debug.Log("Screen not yet clicked. Stabilizing...");
            flickerScreen.StabilizeScreen();
            terminalManager.ScreenClicked();
            isClicked = true;
        }
        Debug.Log("Screen clicked.");
    }
}
