using UnityEngine;

public class EquipmentSystem : MonoBehaviour
{
    [SerializeField]
    private GameObject weaponHolder;  // Parent (e.g., hand bone)

    [SerializeField]
    private GameObject weaponInHand;  // Actual weapon GameObject attached to hand

    [SerializeField]
    private GameObject weaponSheath;  // Parent (e.g., back)

    [SerializeField]
    private GameObject weaponInSheath; // Actual weapon GameObject on back

    private GameObject currentWeapon;

    Animator animator;
    public bool isWeaponDrawn;

    PlayerManager player;

    void Start()
    {
        // Ensure correct default state
        if (weaponInHand != null) weaponInHand.SetActive(false);
        if (weaponInSheath != null) weaponInSheath.SetActive(true);
        currentWeapon = weaponInSheath;
        animator = GetComponent<Animator>();
        player = GetComponent<PlayerManager>();
    }

    public void DrawWeapon()
    {
        if (weaponInHand != null) weaponInHand.SetActive(true);
        if (weaponInSheath != null) weaponInSheath.SetActive(false);
        currentWeapon = weaponInHand;
    }

    public void SheathWeapon()
    {
        if (weaponInHand != null) weaponInHand.SetActive(false);
        if (weaponInSheath != null) weaponInSheath.SetActive(true);
        currentWeapon = weaponInSheath;
    }

    public void ToggleWeaponVisibility()
    {
        isWeaponDrawn = animator.GetBool("weaponDrawn");

        if (isWeaponDrawn)
            DrawWeapon();
        else
            SheathWeapon();
    }

    public void StartDealDamage()
    {
        //Debug.Log("Starting damage");
        //currentWeapon.GetComponentInChildren<DamageDealer>().StartDealDamage();
        player.StartDealDamage();
    }
    public void EndDealDamage()
    {
        //Debug.Log("Ending damage");
        //currentWeapon.GetComponentInChildren<DamageDealer>().EndDealDamage();
        player.EndDealDamage();
    }
}