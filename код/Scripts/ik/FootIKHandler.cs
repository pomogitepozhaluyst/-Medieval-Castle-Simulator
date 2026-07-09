using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(Animator))]
public class GenericStableIK : MonoBehaviour
{
    [System.Serializable]
    public class FootData
    {
        public TwoBoneIKConstraint constraint;
        public Transform target;     
        public Transform footBone;   
        [Range(0, 1)] public float weightSpeed = 15f;
    }

    [Header("Настройки стоп")]
    public FootData leftFoot;
    public FootData rightFoot;

    [Header("Параметры луча")]
    public LayerMask groundLayer;
    public float rayOffset = 0.5f;   
    public float footHeight = 0.05f; 
    public float maxStep = 0.6f;     


    
    void LateUpdate()
    {

        ProcessFoot(leftFoot);
        ProcessFoot(rightFoot);

        
        
        
        
    }

    private void ProcessFoot(FootData foot)
    {
        if (foot.constraint == null || foot.target == null || foot.footBone == null) return;

        
        Vector3 animFootPos = foot.footBone.position;

        RaycastHit hit;
        
        Vector3 rayOrigin = animFootPos + Vector3.up * rayOffset;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, rayOffset + maxStep, groundLayer))
        {
            
            
            Vector3 targetPos = new Vector3(animFootPos.x, hit.point.y + footHeight, animFootPos.z);
            
            
            foot.target.position = targetPos;

            
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, hit.normal);
            

            
            float distanceToGround = animFootPos.y - hit.point.y;
            float targetWeight = (distanceToGround < maxStep) ? 1f : 0f;
            foot.constraint.weight = Mathf.Lerp(foot.constraint.weight, targetWeight, Time.deltaTime * foot.weightSpeed);
        }
        else
        {
            
            foot.constraint.weight = Mathf.Lerp(foot.constraint.weight, 0f, Time.deltaTime * foot.weightSpeed);
            foot.target.position = animFootPos;
        }
    }
}