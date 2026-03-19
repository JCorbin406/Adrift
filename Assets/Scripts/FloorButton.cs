using UnityEngine;

public class FloorButton : MonoBehaviour
{
    [Header("References")]
    public Transform buttonTop;                  // The part of the button that moves
    public GameObject triggerAreaObject;         // The custom trigger collider GameObject

    [Header("Button Behavior")]
    public Vector3 pressedOffset = new Vector3(0, -0.05f, 0);

    private Vector3 originalLocalPos;
    private bool isPressed;
    private Collider triggerCollider;

    void Start()
    {
        if (buttonTop == null)
        {
            Debug.LogError("ButtonTop not assigned!", this);
        }

        if (triggerAreaObject == null)
        {
            Debug.LogError("TriggerAreaObject not assigned!", this);
        }
        else
        {
            triggerCollider = triggerAreaObject.GetComponent<Collider>();
            if (triggerCollider == null || !triggerCollider.isTrigger)
            {
                Debug.LogError("TriggerAreaObject must have a Collider with 'Is Trigger' checked!", triggerAreaObject);
            }
        }

        originalLocalPos = buttonTop.localPosition;
    }

    void OnEnable()
    {
        if (triggerCollider != null)
        {
            TriggerRelay relay = triggerAreaObject.GetComponent<TriggerRelay>();
            if (relay == null)
            {
                relay = triggerAreaObject.AddComponent<TriggerRelay>();
            }
            relay.Register(this);
        }
    }

    public void OnTriggerEntered(Collider other)
    {
        if (other.CompareTag("GravObjet"))
        {
            PressButton();
        }
    }

    public void OnTriggerExited(Collider other)
    {
        if (other.CompareTag("GravObject"))
        {
            ReleaseButton();
        }
    }

    private void PressButton()
    {
        if (isPressed) return;
        isPressed = true;
        buttonTop.localPosition = originalLocalPos + pressedOffset;
        Debug.Log("Button Pressed!");
    }

    private void ReleaseButton()
    {
        if (!isPressed) return;
        isPressed = false;
        buttonTop.localPosition = originalLocalPos;
        Debug.Log("Button Released!");
    }
}
