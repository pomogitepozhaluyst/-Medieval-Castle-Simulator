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
            // Сбрасываем флаг нанесения урона для новой атаки
            // Обновляем направление атаки
            parameters.windUpDirection = 3f;
            
            parameters.isWindup = false;
            animator.SetBool("isWindup", false);
            parameters.isAttacking = false;
            animator.SetBool("isAttacking", false);
            // Для врага: останавливаем навигацию
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = true;
            }
            parameters.ClearBuffer();
        }
    }
    
    // Вызывается на каждом кадре обновления анимации
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        /*if (parameters != null && !damageApplied)
        {
            // Наносим урон в определенный момент анимации (например, на 30% прогресса)
            if (stateInfo.normalizedTime >= 0.3f && stateInfo.normalizedTime < 0.4f)
            {
                //ApplyDamage();
                damageApplied = true;
            }
        }*/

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

            //animator.SetBool("isAttackBlocked", false);
            // Обновляем направление после атаки
            //UpdateAttackDirection(false);
            
            // Для врага: возобновляем навигацию
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = false;
            }
            animator.SetFloat("combatDirection", parameters.windUpDirection);
        }
    }
    


}