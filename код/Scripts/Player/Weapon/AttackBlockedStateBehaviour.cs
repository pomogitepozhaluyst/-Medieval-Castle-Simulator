using UnityEngine;

public class AttackBlockedStateBehaviour : StateMachineBehaviour
{
    private Parameters parameters;
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        
        if (parameters != null)
        {
            parameters.movementLocked = true;
            parameters.isCameraShaking = true;
            
            
            parameters.windUpDirection = 3f;
            
            parameters.isWindup = false;
            animator.SetBool("isWindup", false);
            parameters.isAttacking = false;
            animator.SetBool("isAttacking", false);
            
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = true;
            }
            parameters.ClearBuffer();
        }
    }
    
    
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        

        parameters.isWindup = false;
        animator.SetBool("isWindup", false);
        parameters.isAttacking = false;
        animator.SetBool("isAttacking", false);
        parameters.ClearBuffer();
        if (parameters.enemy != null){
            parameters.MaintainCombatDistance(parameters.enemy.transform.position);
        }
    }

    
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters != null)
        {
            parameters.isWindup = false;
            animator.SetBool("isWindup", false);
            parameters.isAttacking = false;
            animator.SetBool("isAttacking", false);

            parameters.isAttackBlocked = false;
            animator.SetBool("isAttackBlocked", false);

            parameters.movementLocked = false;
            parameters.isCameraShaking = false;
            parameters.ClearBuffer();

            
            
            
            
            
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = false;
            }
            animator.SetFloat("combatDirection", parameters.windUpDirection);
        }
    }
    


}