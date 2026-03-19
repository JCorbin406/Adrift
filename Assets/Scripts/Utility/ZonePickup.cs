using UnityEngine;

public class ZonePickup : MonoBehaviour
{
    [Tooltip("Enter the zone name exactly (e.g., zone1, zone2, ... zone6)")]
    public string zoneName;

    [Header("Visual Animation")]
    public float rotationSpeed = 90f;        // Degrees per second
    public float bobHeight = 0.25f;          // Amplitude of vertical bobbing
    public float bobSpeed = 2f;              // Speed of bobbing in Hz

    private Vector3 initialParentPosition;

    public DoorTrigger doorTrigger;
    private void Start()
    {
        if (transform.parent != null)
        {
            initialParentPosition = transform.parent.position;
        }
    }

    private void Update()
    {
        if (transform.parent != null)
        {
            // Rotate parent around the Y axis
            transform.parent.Rotate(Vector3.up, rotationSpeed * Time.deltaTime, Space.World);

            // Bob parent position up and down
            float offsetY = Mathf.Sin(Time.time * bobSpeed * Mathf.PI * 2f) * bobHeight;
            Vector3 newPosition = initialParentPosition + new Vector3(0f, offsetY, 0f);
            transform.parent.position = newPosition;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && GameManager.Instance != null)
        {
            Debug.Log($"Key for {zoneName} picked up");

            switch (zoneName.ToLower())
            {
                case "zone1":
                    GameManager.Instance.zone1Complete = true;
                    break;
                case "zone2":
                    GameManager.Instance.zone2Complete = true;
                    break;
                case "zone3":
                    GameManager.Instance.zone3Complete = true;
                    break;
                case "zone4":
                    GameManager.Instance.zone4Complete = true;
                    break;
                case "zone5":
                    GameManager.Instance.zone5Complete = true;
                    break;
                case "zone6":
                    GameManager.Instance.zone6Complete = true;
                    break;
                default:
                    Debug.LogWarning("Unrecognized zone name: " + zoneName);
                    break;
            }
            if (doorTrigger != null)
            {
                unlockZoneToPortal();
            }
            Destroy(transform.parent.gameObject);
        }
    }

    public void unlockZoneToPortal()
    {
        doorTrigger.setLock(true);
        doorTrigger.remoteOpen();
    }
}
