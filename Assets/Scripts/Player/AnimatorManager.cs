using Unity.VisualScripting;
using UnityEngine;

public class AnimatorManager : MonoBehaviour
{
    public Animator animator;
    int horizontal;
    int vertical;
    int speed;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        horizontal = Animator.StringToHash("Horizontal");
        vertical = Animator.StringToHash("Vertical");
        speed = Animator.StringToHash("Speed");
    }

    public void PlayTargetAnimation(string targetAnimation, bool isInteracting)
    {
        animator.SetBool("isInteracting", isInteracting);
        animator.CrossFade(targetAnimation, 0.2f);
    }

    public void UpdateAnimatorValues(float horizontalMovement, float verticalMovement, bool isSprinting)
    {
        //Animation Snapping
        float snappedHorizontal;
        float snappedVertical;

        #region Snapped Horizontal
        if (horizontalMovement > 0 && horizontalMovement < 0.55f)
        {
            snappedHorizontal = 0.5f;
        }
        else if (horizontalMovement > 0.55f)
        {
            snappedHorizontal = 1.0f;
        }
        else if (horizontalMovement < 0 && horizontalMovement > -0.55f)
        {
            snappedHorizontal = -0.5f;
        }
        else if (horizontalMovement < -0.55f)
        {
            snappedHorizontal = 1.0f;
        }
        else
        {
            snappedHorizontal = 0.0f;
        }
        #endregion

        #region Snapped Vertical
        if (verticalMovement > 0 && verticalMovement < 0.55f)
        {
            snappedVertical = 0.5f;
        }
        else if (verticalMovement > 0.55f)
        {
            snappedVertical = 1.0f;
        }
        else if (verticalMovement < 0 && verticalMovement > -0.55f)
        {
            snappedVertical = -0.5f;
        }
        else if (verticalMovement < -0.55f)
        {
            snappedVertical = 1.0f;
        }
        else
        {
            snappedVertical = 0.0f;
        }
        #endregion

        if (isSprinting)
        {
            snappedVertical = 2;
            snappedHorizontal = horizontalMovement;
        }

        animator.SetFloat(horizontal, snappedHorizontal, 0.1f, Time.deltaTime);
        animator.SetFloat(vertical, snappedVertical, 0.1f, Time.deltaTime);

        float movementSpeed = new Vector2(horizontalMovement, verticalMovement).magnitude;
        animator.SetFloat(speed, movementSpeed, 0.1f, Time.deltaTime);

    }

    public void PlayTargetTrigger(string triggerName)
    {
        // Reset conflicting triggers if necessary
        animator.ResetTrigger("Arm");
        animator.ResetTrigger("Disarm");

        if (triggerName != "Attack")
        {
            animator.ResetTrigger("Attack"); // Prevent leftover attack triggers from triggering extra transitions
        }

        animator.SetTrigger(triggerName);

        if (triggerName == "Arm")
        {
            animator.SetBool("weaponDrawn", true);
        }
        else if (triggerName == "Disarm")
        {
            animator.SetBool("weaponDrawn", false);
        }
    }




}
