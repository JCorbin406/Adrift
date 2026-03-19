using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    [SerializeField] private int triggerIndex = 0;  // Set in Inspector to match window index
    private bool triggered = false;
    public CursorLocker cursorLocker;

    private void OnTriggerEnter(Collider other)
    {
        if (triggered) return;
        if (!other.CompareTag("Player")) return;
        if (tutorialManager == null) return;

        // Only allow this trigger to activate if its index matches the manager's expected index
        if (tutorialManager.CurrentIndex == triggerIndex)
        {

            triggered = true;
            cursorLocker.UnlockCursor();
            tutorialManager.ShowNextTutorial();

            // Optional: destroy or disable the trigger to be safe
            Destroy(this);  // Or: gameObject.SetActive(false);
        }
    }
}
