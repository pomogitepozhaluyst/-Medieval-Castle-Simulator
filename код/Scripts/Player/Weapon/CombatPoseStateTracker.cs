using UnityEngine;

public class CombatPoseStateTracker : StateMachineBehaviour
{
    public bool applyToParent = true;
    
    private Transform parentTransform;
    private Parameters parameters;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        
        if (applyToParent && animator.transform.parent != null)
        {
            parentTransform = animator.transform.parent;
        }
        else
        {
            parentTransform = animator.transform;
        }
    }
    
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parentTransform == null) return;
        if (parameters.movementDirectionX != 0 || parameters.movementDirectionY != 0) return;
        
      
       
    }
}
