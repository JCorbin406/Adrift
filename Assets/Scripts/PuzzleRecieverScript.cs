using UnityEngine;

public class PuzzleRecieverScript : MonoBehaviour
{
    public DoorTrigger Door;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    
    void OnTriggerEnter(Collider c)
    {
        if(c.tag == "PuzzleSolution"|| c.tag == "GravObject")
        {
            Door.setLock(true);
            Door.remoteOpen();
        }
    }
}
