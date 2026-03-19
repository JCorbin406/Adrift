using UnityEngine;
using TMPro;

public class GameProgress : MonoBehaviour
{
    [Header("Zone Text Objects (1–6), Final = 7")]
    public TextMeshPro zone1Text;
    public TextMeshPro zone2Text;
    public TextMeshPro zone3Text;
    public TextMeshPro zone4Text;
    public TextMeshPro zone5Text;
    public TextMeshPro zone6Text;
    public TextMeshPro finalZoneText;

    [Header("Door Trigger to open when complete")]
    public DoorTrigger doorTrigger;

    private bool doorOpened = false;

    private void Update()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.zone1Complete)
            zone1Text.color = Color.green;

        if (GameManager.Instance.zone2Complete)
            zone2Text.color = Color.green;

        if (GameManager.Instance.zone3Complete)
            zone3Text.color = Color.green;

        if (GameManager.Instance.zone4Complete)
            zone4Text.color = Color.green;

        if (GameManager.Instance.zone5Complete)
            zone5Text.color = Color.green;

        if (GameManager.Instance.zone6Complete)
            zone6Text.color = Color.green;

        if (GameManager.Instance.gameComplete)
        {
            finalZoneText.color = Color.green;

            if (!doorOpened && doorTrigger != null)
            {
                doorTrigger.remoteOpen();
                doorOpened = true;
            }
        }
    }
}
