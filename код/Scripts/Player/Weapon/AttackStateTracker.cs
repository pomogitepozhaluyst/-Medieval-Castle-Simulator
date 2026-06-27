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
            //animator.SetFloat("windUpDirection", parameters.windUpDirection);
            // Обновляем направление атаки
            parameters.UpdateAttackDirection();
            
            // Для врага: останавливаем навигацию
            /*if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = true;
            }*/
            parameters.ClearBuffer();
        }
    }
    
    // Вызывается на каждом кадре обновления анимации
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters.enemy != null){
            parameters.MaintainCombatDistance(parameters.enemy.transform.position);
        }
        /*if (parameters.attackBuffered)
        {
            parameters.windUpDirection = parameters.bufferedAttackDirection;
        }*/
        /*if (stateInfo.normalizedTime >= 0.7f && parameters.isAttackBlocked != true && parameters.attackBuffered == true)
        {
            parameters.isWindup = true;
            animator.SetBool("isWindup", true);
            animator.SetBool("isAttackBuffered", true);
        }*/
        /*else
        {
            parameters.ClearBuffer();
        }*/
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
            
            // Для врага: возобновляем навигацию
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = false;
            }
            //parameters.UpdateAttackDirection();
            //animator.SetFloat("windUpDirection", parameters.windUpDirection);
        }
        
        if (animator.GetNextAnimatorStateInfo(layerIndex).IsName("windUp")){
            parameters.isWindup = true;
            animator.SetBool("isWindup", true);
            
            //animator.SetBool("isAttackBuffered", true);
        }
    }
    


}