using UnityEngine;
using System.Collections;

public class PlayerLocomotion : MonoBehaviour
{
    PlayerManager playerManager;
    InputManager inputManager;
    AnimatorManager animatorManager;

    Vector3 moveDirection;
    Transform cameraObject;
    Rigidbody playerRigidbody;

    [Header("Falling Speed")]
    public float inAirTimer;
    public float leapingVelocity = 5f;
    //public float fallingVelocity = 50f;
    public float rayCastHeightOffset = 0.5f;
    public float maxDistance = 1.0f;
    public LayerMask groundLayer;

    [Header("Movement Flags")]
    public bool isSprinting;
    public bool isGrounded;
    public bool isJumping;

    [Header("Movement Speeds")]
    public float walkingSpeed = 1.5f;
    public float runningSpeed = 5.0f;
    public float sprintingSpeed = 7.0f;
    public float airControlMultiplier = 0.5f;
    public float rotationSpeed = 15.0f;

    [Header("Jump Speeds")]
    public float jumpHeight = 3.0f;
    public float gravityIntensity = 9.81f;

    [Header("Gravity")]
    public Transform gravityFrame;

    private Vector3 platformVelocity = Vector3.zero;
    private VelocityReporter currentPlatform = null;

    private void Awake()
    {
        inputManager = GetComponent<InputManager>();
        playerRigidbody = GetComponent<Rigidbody>();
        cameraObject = Camera.main.transform;
        playerManager = GetComponent<PlayerManager>();
        animatorManager = GetComponent<AnimatorManager>();
        isGrounded = true;
    }

    public void HandleAllMovement()
    {
        HandleFallingAndLanding();

        if (playerManager.isInteracting && isGrounded)
        {
            return;
        }

        HandleMovement();
        HandleRotation();
    }

    private void HandleMovement()
    {
        if (playerManager.isInteracting && isGrounded)
        {
            playerRigidbody.linearVelocity = new Vector3(0f, playerRigidbody.linearVelocity.y, 0f);
            return;
        }

        if (isJumping) return;

        Vector3 forward = Vector3.ProjectOnPlane(cameraObject.forward, gravityFrame.up).normalized;
        Vector3 right = Vector3.ProjectOnPlane(cameraObject.right, gravityFrame.up).normalized;

        moveDirection = forward * inputManager.verticalInput + right * inputManager.horizontalInput;
        moveDirection.Normalize();


        float currentSpeed;

        if (!isGrounded)
        {
            // Airborne movement control
            currentSpeed = runningSpeed * airControlMultiplier;
        }
        else if (isSprinting)
        {
            currentSpeed = sprintingSpeed;
        }
        else if (inputManager.moveAmount >= 0.5f)
        {
            currentSpeed = runningSpeed;
        }
        else
        {
            currentSpeed = walkingSpeed;
        }

        Vector3 movementVelocity = moveDirection * currentSpeed;
        Vector3 verticalVelocity = Vector3.Project(playerRigidbody.linearVelocity, gravityFrame.up);
        Vector3 horizontalVelocity = Vector3.ProjectOnPlane(movementVelocity, gravityFrame.up);
        //playerRigidbody.linearVelocity = horizontalVelocity + verticalVelocity;
        playerRigidbody.linearVelocity = horizontalVelocity + verticalVelocity + platformVelocity;
    }

    private void HandleRotation()
    {
        Vector3 targetDirection = cameraObject.forward * inputManager.verticalInput +
                                  cameraObject.right * inputManager.horizontalInput;

        //targetDirection.Normalize();
        //targetDirection.y = 0;

        //if (targetDirection == Vector3.zero)
        //{
        //    targetDirection = transform.forward;
        //}

        //Quaternion targetRotation = Quaternion.LookRotation(targetDirection);
        //Quaternion playerRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        //transform.rotation = playerRotation;
        targetDirection = Vector3.ProjectOnPlane(targetDirection, gravityFrame.up).normalized;

        if (targetDirection == Vector3.zero)
            targetDirection = transform.forward;

        Quaternion targetRotation = Quaternion.LookRotation(targetDirection, gravityFrame.up);
        Quaternion smoothedRotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);

        transform.rotation = smoothedRotation;
    }
    private void HandleFallingAndLanding()
    {
        RaycastHit hit;
        Vector3 gravityDir = -gravityFrame.up;
        Vector3 rayCastOrigin = transform.position + (gravityFrame.up * rayCastHeightOffset);
        Vector3 targetPosition = transform.position;

        // Apply gravity if not grounded
        if (!isGrounded && !isJumping)
        {
            if (!playerManager.isInteracting)
            {
                animatorManager.PlayTargetAnimation("Falling", true);
            }

            inAirTimer += Time.deltaTime;
            playerRigidbody.AddForce(gravityDir * gravityIntensity, ForceMode.Acceleration);
        }

        // Perform spherecast to detect ground
        if (Physics.SphereCast(rayCastOrigin, 0.2f, gravityDir, out hit, maxDistance, groundLayer))
        {
            if (!isGrounded && inAirTimer > 0.2f)
            {
                animatorManager.PlayTargetAnimation("Landing", true);
                playerRigidbody.linearVelocity = Vector3.zero;
            }

            // Snap to the ground if needed
            if (!isJumping && hit.distance > 0.05f)
            {
                Vector3 toHitPoint = hit.point - transform.position;
                Vector3 snapOffset = Vector3.Project(toHitPoint, gravityDir);
                transform.position += snapOffset;
            }

            // Set target position along the gravity direction
            Vector3 toHitFromTarget = hit.point - targetPosition;
            Vector3 projected = Vector3.Project(toHitFromTarget, gravityDir);
            targetPosition += projected;

            inAirTimer = 0.0f;
            isGrounded = true;

            if (hit.collider.CompareTag("MovingPlatform"))
            {
                currentPlatform = hit.collider.GetComponent<VelocityReporter>();
                platformVelocity = currentPlatform != null ? currentPlatform.velocity : Vector3.zero;
            }
            else
            {
                currentPlatform = null;
                platformVelocity = Vector3.zero;
            }

        }
        else
        {
            isGrounded = false;
        }

        // Smooth position adjustment if grounded
        if (isGrounded && !isJumping)
        {
            if (playerManager.isInteracting || inputManager.moveAmount > 0)
            {
                transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime / 0.1f);
            }
            else
            {
                transform.position = targetPosition;
            }
        }
    }


    //public void HandleJump()
    //{
    //    if (isGrounded)
    //    {
    //        animatorManager.animator.SetBool("isJumping", true);
    //        animatorManager.PlayTargetAnimation("Running Jump", false);

    //        float jumpVelocity = Mathf.Sqrt(2f * gravityIntensity * jumpHeight);
    //        Vector3 jumpDirection = gravityFrame.up * jumpVelocity;
    //        Vector3 horizontal = Vector3.ProjectOnPlane(moveDirection, gravityFrame.up);

    //        playerRigidbody.linearVelocity = horizontal + jumpDirection;
    //    }
    //}

    public void HandleJump()
    {
        if (isGrounded)
        {
            animatorManager.animator.SetBool("isJumping", true);
            animatorManager.PlayTargetAnimation("Running Jump", false);

            float jumpVelocity = Mathf.Sqrt(2f * gravityIntensity * jumpHeight);
            Vector3 jumpDirection = gravityFrame.up * jumpVelocity;

            // Preserve existing horizontal velocity
            Vector3 currentVelocity = playerRigidbody.linearVelocity;
            Vector3 horizontalVelocity = Vector3.ProjectOnPlane(currentVelocity, gravityFrame.up);

            playerRigidbody.linearVelocity = horizontalVelocity + jumpDirection;
        }
    }


    private IEnumerator ResetAnimatorSpeedNextFrame()
    {
        yield return null; // wait one frame
        animatorManager.animator.speed = 1.0f;
    }

    private void OnDrawGizmosSelected()
    {
        if (gravityFrame == null)
            return;

        Vector3 rayCastOrigin = transform.position + (gravityFrame.up * rayCastHeightOffset);
        Vector3 rayDirection = -gravityFrame.up;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(rayCastOrigin, rayCastOrigin + rayDirection * maxDistance);

        if (Physics.SphereCast(rayCastOrigin, 0.2f, rayDirection, out RaycastHit hit, maxDistance, groundLayer))
        {
            Gizmos.color = Color.red;
            Gizmos.DrawSphere(hit.point, 0.1f);
        }
    }

}