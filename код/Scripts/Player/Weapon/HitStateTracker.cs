using UnityEngine;

public class HitStateTracker : StateMachineBehaviour
{
    private Parameters parameters;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        parameters.animator.SetBool("isHit", false);
        parameters.isHit = false;

    }


    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters != null)
        {
            if (stateInfo.normalizedTime < 0.6)
            {
                parameters.movementLocked = true;
            }
        }
    }    
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters != null)
        {
            parameters.movementLocked = false;
            parameters.isHit = false;
        }
    }
}
