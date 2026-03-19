using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    public GameObject[] tutorialWindows;
    public GameObject cursorManager;
    public GameObject reticle;
    public MonoBehaviour cameraControl;
    public InputManager playerInput;

    public int CurrentIndex { get; private set; } = 2;

    public void ShowNextTutorial()
    {
        if (CurrentIndex < tutorialWindows.Length)
        {
            tutorialWindows[CurrentIndex].SetActive(true);

            // Disable the cursor manager and reticle
            if (cursorManager != null) cursorManager.SetActive(false);
            if (reticle != null) reticle.SetActive(false);
            if (playerInput != null) playerInput.enabled = false;

            // Disable the camera control
            if (cameraControl != null) cameraControl.enabled = false;

            CurrentIndex++;
        }
    }
}
