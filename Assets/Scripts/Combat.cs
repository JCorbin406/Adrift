using UnityEngine;
using System.Collections;

public class Combat : MonoBehaviour
{
    public Animator anim;
    public SpiderNavigation spiderNav;

    [Header("Spider Health Settings")]
    public float currentHealth;
    public float maxHealth = 100; //this can be changed depending on the enemy we are attaching this script to

    [Header("Spider Combat Settings")]
    public bool takenDamage = false;
    public float dealDamage = 1;
    public Transform player;
    private AudioSource audioSource;
    public SkinnedMeshRenderer smr;
    public AudioClip audioClip;
    // private bool canDealDamage = true;

    public Vector3 knockbackDir;

    public SphereCollider attackCollider;
    public LayerMask damageableLayers;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        anim = GetComponent<Animator>();
        spiderNav = GetComponent<SpiderNavigation>();
    }

    public void SpiderTakeDamage(float damage, Vector3 knockbackDir)
    {
        if (currentHealth <= 0)
            {
                return;
            }
        //Spider will take damage from the player
        //Debug.Log("Spider has been hit");
        //spiderNav.hit = true; //in order to apply the Knockback effect
        // takenDamage = tookDamage; //true or false based on whether damage has been registered by the player
        currentHealth -= damage;
        if (currentHealth <= 20)
        {
            smr.material.color = new Color(255, 0, 0);
        } 
        //Debug.Log("Weapon damage: " + damage);
        if (currentHealth > 0)
        {
            //Debug.Log("Calling Knockback");
            spiderNav.ApplyKnockback(knockbackDir);
        }
        else
        {
            EnemyManager.Instance.UnregisterEnemy(this.gameObject);
            anim.SetTrigger("isDead");
            spiderNav.isDead = true;
            if (spiderNav.agent.enabled)
            {
                spiderNav.agent.enabled = false;
            }

            if (spiderNav.rb != null)
            {
                spiderNav.rb.linearVelocity = Vector3.zero;
                spiderNav.rb.angularVelocity = Vector3.zero;
                spiderNav.rb.isKinematic = true;
            }

            SpiderChasing chasing = GetComponent<SpiderChasing>();
            chasing.isDead = true;
            SpiderSoundTrigger spiderSoundTrigger = GetComponentInChildren<SpiderSoundTrigger>();
            spiderSoundTrigger.isDead = true;

            Destroy(this.gameObject, 4f);
        }
        
        //Debug.Log("Current health of spider:" + currentHealth);
    }

    public void DealDamage(){
        Vector3 worldCenter = attackCollider.transform.TransformPoint(attackCollider.center);
        float radius = attackCollider.radius * attackCollider.transform.lossyScale.x;

        Collider[] hits = Physics.OverlapSphere(worldCenter, radius, damageableLayers);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Player"))
                continue;
            // Debug.Log("Hit: " + hit.name);
            if (GameManager.Instance.godMode)
            {
                dealDamage = 0f;
            }
            PlayerManager player = hit.GetComponent<PlayerManager>();
            player.PlayerTakeDamage(dealDamage); //spider will deal damage to the player
        }
    }

    // void OnTriggerStay(Collider c)
    // {
    //     if (c.gameObject.CompareTag("Player"))
    //     {

    //         //PlayerManager cp = c.GetComponent<PlayerManager>();
    //         // if (cp != null && canDealDamage)
    //         // {
    //         //     // StartCoroutine(SpiderDealsDamage(cp));
    //         //     // anim.SetTrigger("attack");
    //         //     // anim.SetBool("nearPlayer", true);
    //         //     anim.SetTrigger("attack");
    //         // }
    //         // } else {
    //         //     anim.SetBool("nearPlayer", false);
    //         // }

    //         anim.SetTrigger("attack");
    //     }
    // }

    // void OnTriggerExit(Collider c)
    // {
    //     if (c.gameObject.CompareTag("Player"))
    //     {
    //         anim.SetBool("isWalking", true);
    //         Debug.Log("Player has escaped");
    //         //call the next waypoint for the agent to move to
    //         spiderNav.ResumeWaypoint();
    //         // player = null;
    //         anim.SetBool("nearPlayer", false);
    //     }
    // }

    // private IEnumerator SpiderDealsDamage()
    // {
    //     canDealDamage = false;
    //    //anim.SetBool("nearPlayer", true);
    //     //damage the player
    //     player = collidedPlayer?.transform;
    //     Debug.Log("Damaging the player with damage:" + dealDamage);
    //     if (collidedPlayer!=null)
    //     {
    //         collidedPlayer.PlayerTakeDamage(dealDamage);
    //     }
    //     yield return new WaitForSeconds(2f);
    //     canDealDamage = true;
    // }

}
