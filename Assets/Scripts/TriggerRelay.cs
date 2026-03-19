using UnityEngine;

public class TriggerRelay : MonoBehaviour
{
    private FloorButton button;

    public void Register(FloorButton floorButton)
    {
        button = floorButton;
    }

    void OnTriggerEnter(Collider other)
    {
        button?.OnTriggerEntered(other);
    }

    void OnTriggerExit(Collider other)
    {
        button?.OnTriggerExited(other);
    }
}
