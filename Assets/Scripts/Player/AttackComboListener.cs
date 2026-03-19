using UnityEngine;

public class AttackComboListener : StateMachineBehaviour
{
    private bool transitioned = false;

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (transitioned) return;

        // Only allow transition after 80% of animation duration
        if (stateInfo.normalizedTime > 0.8f)
        {
            PlayerManager playerManager = animator.GetComponent<PlayerManager>();
            if (playerManager != null && playerManager.comboQueued)
            {
                animator.SetTrigger("Attack");
                playerManager.comboQueued = false;
                transitioned = true;
            }
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Reset combo state if no transition occurred
        PlayerManager playerManager = animator.GetComponent<PlayerManager>();
        if (playerManager != null && !transitioned)
        {
            playerManager.comboQueued = false;
        }

        transitioned = false;
    }
}
