using UnityEngine;
using UnityEngine.AI;

public class SpiderChasing : MonoBehaviour
{
    public SpiderNavigation spiderNav;
    private NavMeshAgent agent;
    public SphereCollider detectionCollider;
    private bool playerFound = false;

    private float stoppingDistance = 0.5f;
    private Animator anim;
    public Transform offsetObject;

    public LayerMask damageableLayers;

    public bool isDead = false;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        spiderNav = GetComponent<SpiderNavigation>();
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead) return;
        DetectPlayer();
    }

    private void DetectPlayer()
    {
        playerFound = false;

        Vector3 detectRadius = detectionCollider.transform.TransformPoint(detectionCollider.center);
        float radius = detectionCollider.radius * detectionCollider.transform.lossyScale.x;

        Collider [] hitColliders = Physics.OverlapSphere(detectRadius, radius, damageableLayers);
        foreach (var hit in hitColliders)
        {
            if (hit.CompareTag("Player"))
            {
                // Debug.Log("Player found");
                playerFound = true;
                spiderNav.SetChase(true);

                Vector3 toPlayer = (hit.transform.position - offsetObject.position).normalized;
                Vector3 adjustedDistance = hit.transform.position - toPlayer * stoppingDistance;

                float distance = Vector3.Distance(offsetObject.transform.position, hit.transform.position);

                if (distance > stoppingDistance)
                {
                    agent.isStopped = false;
                    agent.SetDestination(adjustedDistance); //if the spider is NOT near the offset GameObject
                    //anim.SetBool("nearPlayer", false);
                }
                else
                {
                    if (!agent.isStopped)
                    {
                        agent.isStopped = true;
                    }
                    anim.SetTrigger("attack");
                }
            }
        }
        if (!playerFound)
        {
            agent.isStopped = false;
            spiderNav.SetChase(false);
            anim.SetBool("nearPlayer", false);
            spiderNav.ResumeWaypoint();
        }
    }
}
