using UnityEngine;

public class TerminalTrigger : MonoBehaviour
{
    public GameObject terminalUI;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            terminalUI.SetActive(true);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            terminalUI.SetActive(false);
        }
    }
}
