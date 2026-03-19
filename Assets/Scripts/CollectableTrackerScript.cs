using UnityEngine;

public class CollectableTrackerScript : MonoBehaviour
{
    public int numLeft;
    public DoorTrigger Door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void collected()
    {
        numLeft--;
        if (numLeft <= 0)
        {
            Door.setLock(true);
            Door.remoteOpen();
        }
    }
}
