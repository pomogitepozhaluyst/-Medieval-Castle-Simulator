using UnityEngine;
using UnityEngine.AI;

public class RootMotionController : MonoBehaviour
{
    private Parameters parameters;
    public bool isPlayer;
    
    void Start()
    {
        parameters = GetComponentInParent<Parameters>();
        
        if (parameters == null) 
        {
            Debug.LogError("Parameters not found in parent!");
            return;
        }
        
        
        if (parameters.navMeshAgent != null && !isPlayer)
        {
            parameters.navMeshAgent.updatePosition = false;
            parameters.navMeshAgent.updateRotation = false;
        }
    }
    
void OnAnimatorMove()
{
    if (parameters == null || parameters.animator == null) return;
    
    
    if (parameters.animator.GetBool("isAttacking") || parameters.animator.GetBool("isPerfectBlocking") || parameters.animator.GetBool("isHit") || parameters.animator.GetBool("isAttackBlocked") || !isPlayer)
    {
        Transform parent = transform.parent;
        if (parent != null)
        {
            CharacterController controller = parent.GetComponent<CharacterController>();
            
            if (controller != null)
            {
                
                Vector3 delta = parameters.animator.deltaPosition;
                delta.y = 0; 
                
                
                controller.Move(delta);
                
                
                
            }
        }
    }
}
    void Update()
    {
        
    }
}