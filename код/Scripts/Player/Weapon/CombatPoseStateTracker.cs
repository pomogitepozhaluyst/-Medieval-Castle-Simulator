using UnityEngine;

public class CombatPoseStateTracker : StateMachineBehaviour
{
    public bool applyToParent = true;
    
    private Transform parentTransform;
    private Parameters parameters;
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (parameters == null) parameters = animator.GetComponentInParent<Parameters>();
        // Получаем родительский transform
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
        // Применяем root motion к родителю
      //  parentTransform.position += new Vector3(animator.deltaPosition.x, 0f, animator.deltaPosition.z);
       // parentTransform.rotation *= animator.deltaRotation;
    }
}
