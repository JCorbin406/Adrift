using UnityEngine;

public class ZonePortalUnlock : MonoBehaviour
{
    public DoorTrigger doorTrigger;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public void unlockZoneToPortal()
    {
        //Debug.Log(GameManager.Instance.zone1complete);
        doorTrigger.setLock(true);
        doorTrigger.remoteOpen();
    }
}
