using UnityEngine;

public class BowStateTracker: StateMachineBehaviour
{
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("isNeedRecharging", false);
    }

    
    
    
    
    

     
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("isNeedRecharging", false);
    }

    
    
    
    
    

    
    
    
    
    
}
