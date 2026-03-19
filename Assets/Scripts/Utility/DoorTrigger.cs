using UnityEngine;

public class DoorTrigger : MonoBehaviour
{
    public Animator doorAnimator;
    public bool canOpen = true;
    public bool keepOpen = false;
    void OnTriggerEnter(Collider c)
    {
        Debug.Log("entered trigger");
        if (c.CompareTag("Player")&&canOpen)
        {
            Debug.Log("Door opening");
            doorAnimator.ResetTrigger("close");
            doorAnimator.SetTrigger("open");
        }
    }

    void OnTriggerExit(Collider c)
    {
        if (c.CompareTag("Player")&&canOpen&&!keepOpen)
        {
            Debug.Log("Door closing");
            doorAnimator.ResetTrigger("open");
            doorAnimator.SetTrigger("close");
        }
    }
    public void setLock(bool key)
    {
        canOpen = key;
    }
    public void remoteOpen()
    {
        if (canOpen)
        {
            Debug.Log("Door opening remotely");
            doorAnimator.ResetTrigger("close");
            doorAnimator.SetTrigger("open");
            keepOpen = true;
        }
    }
}
