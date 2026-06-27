using UnityEngine;

public class WindupStateBehaviour : StateMachineBehaviour
{
    private Parameters parameters;
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        
        if (parameters != null)
        {
            parameters.UseStamina(10f);
            parameters.originalEnemyPosition = parameters.enemy.transform.position;
            parameters.MaintainCombatDistance(parameters.enemy.transform.position);
            parameters.attackBuffered = false;
            animator.SetBool("isAttackBuffered", false);
            parameters.showPerfectBlockIndicator = true;
            parameters.movementLocked = true;
            animator.SetFloat("attackDirection", animator.GetFloat("windUpDirection"));
            // Для врага: если это враг, останавливаем навигацию
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = true;
            }
            
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {

        if (parameters.enemy != null && stateInfo.normalizedTime < 0.8f) {
            parameters.RotateTowardsEnemy(10f);
            parameters.MaintainCombatDistance(parameters.enemy.transform.position);
        }
        // Проверяем в нужный момент времени
       // if (stateInfo.normalizedTime >= 0.9f && !parameters.isAttacking)
       // {
            
            /*if (parameters.isAttackBlocked)
            {
                parameters.animator.SetBool("isAttackBlocked", true);
                //if (parameters.animator.GetFloat("combatDirection") != 2f)
                //{
                    parameters.isAttacking = true;
                    parameters.animator.SetBool("isAttacking", true);
                //}
            }
            else
            {*/
             //   parameters.isAttacking = true;
             //   parameters.animator.SetBool("isAttacking", true);
            //}
       // }

    }    
    
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters != null)
        {

            parameters.isWindup = false;
            animator.SetBool("isWindup", false);
            parameters.showPerfectBlockIndicator = false;

        }
        
    }
}