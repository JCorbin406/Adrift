using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ReticleController : MonoBehaviour
{
    [Header("Reticle UI")]
    public Image reticleDefault1;
    public Image reticleDefault2;
    public Image reticleDefaultSprint;
    public Image reticleWeapon;
    public Image reticleWeaponSprint;

    [Header("References")]
    public PlayerManager playerManager;
    public InputActionReference sprintAction; // assign via Inspector

    private void OnEnable()
    {
        sprintAction?.action.Enable();
    }

    private void OnDisable()
    {
        sprintAction?.action.Disable();
    }

    private void Update()
    {
        bool isSprinting = sprintAction != null && sprintAction.action.IsPressed();
        bool weaponDrawn = playerManager != null && playerManager.weaponDrawn;

        ShowReticle(weaponDrawn, isSprinting);
    }

    private void ShowReticle(bool weaponDrawn, bool isSprinting)
    {
        // Disable all first
        reticleDefault1.enabled = false;
        reticleDefault2.enabled = false;
        reticleDefaultSprint.enabled = false;
        reticleWeapon.enabled = false;
        reticleWeaponSprint.enabled = false;

        // Then enable based on state
        if (weaponDrawn && isSprinting)
        {
            reticleWeaponSprint.enabled = true;
        }
        else if (weaponDrawn)
        {
            reticleWeapon.enabled = true;
        }
        else if (isSprinting)
        {
            reticleDefaultSprint.enabled = true;
        }
        else
        {
            reticleDefault1.enabled = true;
            reticleDefault2.enabled = true;
        }
    }
}
