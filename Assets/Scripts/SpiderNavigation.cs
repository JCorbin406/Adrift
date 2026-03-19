using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class SpiderNavigation : MonoBehaviour
{
    private Animator anim;
    public GameObject[] waypoints;
    public NavMeshAgent agent;

    [Header("Navigation Settings")]
    private int currentWaypoint = -1;
    public bool isChasing = false;
    public Rigidbody rb;

    [Header("Knockback Settings")]
    public float knockbackMag = 1.0f; //change this value when attaching this to Alpha enemy
    private Vector3 knockbackDir;
    //public bool hit = false;
    private Vector3 knockbackForce;
    //public bool hit;
    public bool isDead = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        rb = GetComponent<Rigidbody>();
        anim.SetBool("isWalking", true);
        GoToNextWaypoint();
        //Debug.Log("Starting walk");
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;

        if (agent != null) //check if the spider is dead or not
        {
            if (!isChasing)
            {
                if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
                {
                    //Debug.Log("Going to next waypoint");
                    GoToNextWaypoint();
                }
            }
            if (agent.hasPath)
            {
                Vector3 desiredVelocity = agent.desiredVelocity;
                rb.linearVelocity = new Vector3(desiredVelocity.x, 0.0f, desiredVelocity.z);
                // Base rotation off the projection of the waypoint into the horizontal plane
                Vector3 desiredPosition = agent.steeringTarget;
                Vector3 direction = (desiredPosition - agent.transform.position).normalized;
                Quaternion lookRotation = Quaternion.LookRotation(direction);
                Quaternion flippedRotation = lookRotation * Quaternion.Euler(0, 180, 0);
                agent.transform.rotation = Quaternion.Slerp(agent.transform.rotation, flippedRotation, 10f);
            }
            // if (hit){
            //     ApplyKnockback(knockbackDir);
            // }
        }
    }

    public void SetChase(bool val)
    {
        isChasing = val;
    }

    public void GoToNextWaypoint()
    {
        anim.SetBool("isWalking", true);

        if (waypoints.Length == 0)
        {
            return;
        }
        currentWaypoint++;

        if (currentWaypoint >= waypoints.Length)
        {
            currentWaypoint = 0;
        }
        agent.SetDestination(waypoints[currentWaypoint].transform.position);
        
    }

    public void ResumeWaypoint()
    {
        anim.SetBool("isWalking", true);
        agent.SetDestination(waypoints[currentWaypoint].transform.position);
    }

    public void ApplyKnockback(Vector3 knockback)
    {
        //Debug.Log("Applying Knockback");
        knockbackDir = knockback;
        knockbackForce = knockbackMag * knockbackDir.normalized;
        rb.AddForce(knockbackForce, ForceMode.Impulse);
    }
}
