using UnityEngine;
using UnityEngine.AI;

public class PatrolWithKey : MonoBehaviour
{
    public Transform[] waypoints;
    public GameObject infoPanel;             // Get the cable popup
    public GameObject missionCompletePopup;  // Mission complete popup

    public CableTracker cableTracker;

    private int currentIndex = 0;
    private NavMeshAgent agent;

    private void Start()
    {
        infoPanel.SetActive(false);
        missionCompletePopup.SetActive(false);

        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;

        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[currentIndex].position);
        }
    }

    private void Update()
    {
        if (waypoints.Length == 0) return;

        Vector3 direction = agent.steeringTarget - transform.position;
        direction.y = 0f;
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(-direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }

        if (!agent.pathPending && agent.remainingDistance < 0.2f)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
            agent.SetDestination(waypoints[currentIndex].position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (cableTracker != null && cableTracker.cableCollected)
        {
            missionCompletePopup.SetActive(true);
            infoPanel.SetActive(false);
            StopMovement();
        }
        else
        {
            infoPanel.SetActive(true);
            missionCompletePopup.SetActive(false);
            StopMovement();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        StartMovement();
    }

    private void StopMovement()
    {
        agent.isStopped = true;
    }

    private void StartMovement()
    {
        agent.isStopped = false;
    }
}
