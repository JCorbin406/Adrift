using System.Collections.Generic;
using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    InputManager inputManager;
    PlayerLocomotion playerLocomotion;
    Animator animator;

    public bool isInteracting;
    public bool weaponDrawn = false;
    public bool isGrounded;
    [Header("Player Health Settings")]
    public float currentHealth;
    public float maxHealth = 100;
    public Transform player;
    public HealthBar playerHealthBar;

    private RespawnController respawnCtrl;

    [HideInInspector] public bool comboQueued = false;

    public SphereCollider attackCollider;
    public LayerMask damageableLayers;

    bool canDealDamage;
    List<GameObject> hasDealtDamage;

    public float weaponDamage = 20f;

    private Vector3 knockbackDir;

    private void Awake()
    {
        player = GetComponent<Transform>();
        currentHealth = maxHealth;
        inputManager = GetComponent<InputManager>();
        playerLocomotion = GetComponent<PlayerLocomotion>();
        animator = GetComponent<Animator>();
        if (playerHealthBar != null)
        {
            playerHealthBar.updateHealthBar(currentHealth, maxHealth);
        }
        //gameManager = GetComponent<GameManager>;
        damageableLayers = LayerMask.GetMask("Enemy");
        respawnCtrl = GetComponent<RespawnController>();

        //Debug.Log("Weapon Damage after difficulty: " + scaledDamage);
    }

    private void Update()
    {
        inputManager.HandleAllInputs();

        // Debugging
        if (Input.GetKeyDown(KeyCode.T)) {
            //Debug.Log("Difficult: " + GameManager.Instance.difficulty);
        }
    }

    private void FixedUpdate()
    {
        playerLocomotion.HandleAllMovement();
    }

    private void LateUpdate()
    {
        isInteracting = animator.GetBool("isInteracting");
        playerLocomotion.isJumping = animator.GetBool("isJumping");
        animator.SetBool("isGrounded", playerLocomotion.isGrounded);
        isGrounded = playerLocomotion.isGrounded;
    }

    public void PlayerTakeDamage(float spiderDamage)
    {
        //Debug.Log("Current health of player: " + currentHealth);
        currentHealth -= spiderDamage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (playerHealthBar != null)
        {
            playerHealthBar.updateHealthBar(currentHealth, maxHealth);
        }

        if (currentHealth <= 0)
        {
            respawnCtrl?.Die();
        
        }
    }


    public void PlayerHealthPack(float offsetHealth)
    {
        currentHealth += offsetHealth;
        if (currentHealth > 100)
        {
            currentHealth = maxHealth;
        }
    }
    public void RestoreFullHealth()                 
    {
        currentHealth = maxHealth;
        if (playerHealthBar != null)
            playerHealthBar.updateHealthBar(currentHealth, maxHealth);
    }

  //end the movement
    public void FreezeMovement(bool freeze)        
    {
        enabled                   = !freeze;
        playerLocomotion.enabled  = !freeze;
        inputManager.enabled      = !freeze;
    }
    public void DealDamage()
    {
        Vector3 worldCenter = attackCollider.transform.TransformPoint(attackCollider.center);
        float radius = attackCollider.radius * attackCollider.transform.lossyScale.x;

        Collider[] hits = Physics.OverlapSphere(worldCenter, radius, damageableLayers);

        foreach (Collider hit in hits)
        {
            if (!hit.CompareTag("Enemy"))
                    continue;

            float scaledDamage = weaponDamage * (2 - GameManager.Instance.difficulty);
            //Debug.Log("Scaled Damage: " + scaledDamage);
            Combat combatScript = hit.GetComponent<Combat>();
            knockbackDir = transform.forward;
            //knockbackDir = (hit.transform.position - transform.position).normalized;
            if (combatScript != null)
            {
                combatScript.SpiderTakeDamage(scaledDamage, knockbackDir);
            }

            //finalDamage = weaponDamage * enemyDamageMod * difficultyMod;
            //health = health - finalDamage;
            // This is where you would call function to deal damage
        }
    }

    public void StartDealDamage()
    {
        //canDealDamage = true;
        //hasDealtDamage.Clear();
    }

    public void EndDealDamage()
    {
        //canDealDamage = false;
    }
}
