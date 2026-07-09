using UnityEngine;
using UnityEditor;

public class PerfectBlockStateTracker : StateMachineBehaviour
{
    private Parameters parameters;
    private Parameters enemyParameters;
override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        
        if (parameters != null && parameters.enemy != null)
        {
            
            enemyParameters = parameters.enemy.GetComponent<Parameters>();

            parameters.isCameraShaking = true;
            parameters.isWindup = false;

            if (enemyParameters != null)
            {
                enemyParameters.ClearBuffer();
                enemyParameters.isAttackBlocked = true;
                enemyParameters.animator.SetBool("isAttackBlocked", true);
            }
            
            parameters.movementLocked = true;
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = true;
            }
            parameters.UpdateBlockDirection((int)enemyParameters.animator.GetFloat("attackDirection"));
            
            enemyParameters.attackBuffered = false;
        }
    }

public float startTime = 0.7f; 
    public float rotationSpeed = 10f;

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        
        if (stateInfo.normalizedTime >= startTime && !animator.IsInTransition(layerIndex))
        {
            Parameters parameters = animator.GetComponentInParent<Parameters>();
            if (parameters != null && parameters.enemy != null)
            {
                
                Vector3 targetDir = (parameters.enemy.transform.position - animator.transform.position).normalized;
                targetDir.y = 0;

                if (targetDir.sqrMagnitude > 0.001f)
                {
                    Quaternion targetRot = Quaternion.LookRotation(targetDir);
                    
                    
                    Rigidbody rb = animator.GetComponentInParent<Rigidbody>();
                    if (rb != null)
                    {
                        rb.MoveRotation(Quaternion.Slerp(
                            rb.rotation, 
                            targetRot, 
                            rotationSpeed * Time.deltaTime
                        ));
                    }
                }
            }
        }
    }
override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters != null)
        {
            
            parameters.isAttacking = false;
            parameters.isAttackBlocked = false;
            parameters.movementLocked = false;
            parameters.isCameraShaking = false;
            parameters.isPerfectBlocking = false;
            animator.SetBool("isPerfectBlocking", false);

            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                parameters.navMeshAgent.isStopped = false;
            }
            animator.SetFloat("windUpDirection", parameters.windUpDirection);
        }
        
        enemyParameters = null;
    }
}
