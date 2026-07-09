using UnityEngine;

public class AttackStateBehaviour : StateMachineBehaviour
{
    private Parameters parameters;
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        
        if (parameters != null)
        {

            parameters.isAttacking = true;
            animator.SetBool("isAttacking", true);
            parameters.movementLocked = true;
            parameters.isCameraShaking = true;
            
            
            parameters.UpdateAttackDirection();
            
            
            
    }

    
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters != null)
        {
            parameters.isAttacking = false;
            animator.SetBool("isAttacking", false);
            parameters.isAttackBlocked = false;

            animator.SetBool("isAttackBlocked", false);
            parameters.movementLocked = false;
            parameters.isCameraShaking = false;
            
            
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = false;
            }
            
            
        }
        
        if (animator.GetNextAnimatorStateInfo(layerIndex).IsName("windUp")){
            parameters.isWindup = true;
            animator.SetBool("isWindup", true);
            
            
        }
    }
    


}