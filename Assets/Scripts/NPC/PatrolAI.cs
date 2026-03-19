using UnityEngine;
using UnityEngine.AI;

public class PatrolAI : MonoBehaviour
{
    public Transform[] waypoints;
    public GameObject infoPanel;
    public GameObject missionCompletePopup;
    public bool missionComplete = false;

    private int currentIndex = 0;
    private NavMeshAgent agent;

    void Start()
    {
        infoPanel.SetActive(false);
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;

        if (waypoints.Length > 0)
        {
            agent.SetDestination(waypoints[currentIndex].position);
        }
    }

    void Update()
    {
        if (waypoints.Length == 0) return;

        // Rotate to face direction of movement
        Vector3 direction = agent.steeringTarget - transform.position;
        direction.y = 0f; // ignore vertical difference
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(-direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * 10f);
        }

        // Move to next waypoint
        if (!agent.pathPending && agent.remainingDistance < 0.2f)
        {
            currentIndex = (currentIndex + 1) % waypoints.Length;
            agent.SetDestination(waypoints[currentIndex].position);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (!missionComplete)
            {
                infoPanel.SetActive(true);
                StopMovement();
            }
            else
            {
                missionCompletePopup.SetActive(true);
            }
        }
        StartMovement();
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            infoPanel.SetActive(false);
            missionCompletePopup.SetActive(false);
        }
    }

    public void CompleteMission()
    {
        missionComplete = true;
        infoPanel.SetActive(false);
        missionCompletePopup.SetActive(true);
        StartMovement();
    }

    void StopMovement()
    {
        agent.isStopped = true;
    }

    void StartMovement()
    {
        agent.isStopped = false;
    }
}
