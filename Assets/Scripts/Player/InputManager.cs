using UnityEngine;

public class InputManager : MonoBehaviour
{
    PlayerControls playerControls;
    PlayerLocomotion playerLocomotion;
    AnimatorManager animatorManager;
    PlayerManager playerManager;

    public Vector2 movementInput;
    public Vector2 lookInput;

    public float moveAmount;
    public float verticalInput;
    public float horizontalInput;

    public bool sprintInput;
    public bool jumpInput;

    public bool attackPressed { get; private set; }
    public bool aimPressed { get; private set; }


    private void Awake()
    {
        animatorManager = GetComponent<AnimatorManager>();
        playerLocomotion = GetComponent<PlayerLocomotion>();
        playerManager = GetComponent<PlayerManager>();
    }

    private void OnEnable()
    {
        if (playerControls == null)
        {
            playerControls = new PlayerControls();

            playerControls.PlayerMovement.Move.performed += i => movementInput = i.ReadValue<Vector2>();
            playerControls.PlayerMovement.Move.canceled += i => movementInput = Vector2.zero;
            playerControls.PlayerMovement.Look.performed += i => lookInput = i.ReadValue<Vector2>();
            playerControls.PlayerMovement.Look.canceled += i => lookInput = Vector2.zero;

            playerControls.PlayerActions.Sprint.performed += i => sprintInput = true;
            playerControls.PlayerActions.Sprint.canceled += i => sprintInput = false;

            playerControls.PlayerActions.Jump.performed += i => jumpInput = true;
            playerControls.PlayerActions.Jump.canceled += i => jumpInput = false;

            playerControls.PlayerActions.Arm.performed += i => HandleArmToggle();

            playerControls.PlayerActions.Attack.performed += i => HandleAttackInput();
            playerControls.PlayerActions.Aim.performed += i => aimPressed = true;

        }

        playerControls.Enable();
    }

    private void OnDisable()
    {
        playerControls.Disable();
    }

    public void HandleAllInputs()
    {
        HandleMovementInput();
        HandleSprintingInput();
        HandleJumpInput();
        // HandleActionInput
    }

    private void HandleMovementInput()
    {
        verticalInput = movementInput.y;
        horizontalInput = movementInput.x;
        moveAmount = Mathf.Clamp01(Mathf.Abs(horizontalInput) + Mathf.Abs(verticalInput));
        animatorManager.UpdateAnimatorValues(0, moveAmount, playerLocomotion.isSprinting);
    }

    private void HandleSprintingInput()
    {
        if (sprintInput && moveAmount > 0.5f)
        {
            playerLocomotion.isSprinting = true;
        }
        else
        {
            playerLocomotion.isSprinting = false;
        }
    }

    private void HandleJumpInput()
    {
        if (jumpInput)
        {
            jumpInput = false;
            playerLocomotion.HandleJump();
        }
    }

    private void HandleArmToggle()
    {
        if (playerLocomotion.isGrounded && !playerManager.isInteracting)
        {
            if (playerManager.weaponDrawn)
            {
                animatorManager.PlayTargetTrigger("Disarm");
                playerManager.weaponDrawn = false;
            }
            else
            {
                animatorManager.PlayTargetTrigger("Arm");
                playerManager.weaponDrawn = true;
            }
        }
    }

    private void HandleAttackInput()
    {
        attackPressed = true;

        if (!playerManager.weaponDrawn || !playerLocomotion.isGrounded)
            return;

        if (playerManager.isInteracting)
        {
            playerManager.comboQueued = true;
        }
        else
        {
            animatorManager.PlayTargetTrigger("Attack");
        }
    }

    private void LateUpdate()
    {
        attackPressed = false;
        aimPressed = false;
    }


}
