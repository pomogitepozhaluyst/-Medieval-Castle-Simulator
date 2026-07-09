using UnityEngine;

public class CameraShakeSystem : MonoBehaviour
{
    [Header("Attack Shake Settings")]
    
    [Header("Perfect Block Shake Settings")]
    [SerializeField] private float perfectBlockShakeIntensity = 0.15f;
    [SerializeField] private float perfectBlockShakeDuration = 0.4f;
    
    [Header("Attack Shake Curves")]
    [SerializeField] private AnimationCurve attackShakeCurveX = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(0.1f, 1f),
        new Keyframe(0.3f, -0.3f),
        new Keyframe(0.5f, 0.1f),
        new Keyframe(1, 0)
    );
    
    [SerializeField] private AnimationCurve attackShakeCurveY = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(0.15f, 0.5f),
        new Keyframe(0.4f, -0.2f),
        new Keyframe(1, 0)
    );

    [Header("Perfect Block Shake Curves")]
    [SerializeField] private AnimationCurve perfectBlockShakeCurve = new AnimationCurve(
        new Keyframe(0, 0),
        new Keyframe(0.1f, 1f),
        new Keyframe(0.3f, -0.5f),
        new Keyframe(0.6f, 0.2f),
        new Keyframe(1, 0)
    );

    public  Parameters parameters;
    private Vector3 originalCameraLocalPosition;
    private bool isPerfectBlockShaking = false;

    private float perfectBlockShakeTimer = 0f;
    private Vector3 attackShakeDirection;
    private Vector3 perfectBlockShakeDirection;
    public float rotationSpeed;
    public Quaternion rotationDirection;

    public void Awake()
    {
        if (parameters.cameraHead != null)
        {
            originalCameraLocalPosition = parameters.cameraHead.localPosition;
        }
        else
        {
            Debug.LogWarning("CameraHead не назначен в Parameters!");
        }
    }

    public void Update()
    {
        UpdateAttackShake();
        UpdatePerfectBlockShake();
    }

    public void TriggerAttackShake(float attackDirection)
    {
        if (parameters.cameraHead == null) return;
        
        
       
        
        

        
        
        

        
    }

    public void TriggerPerfectBlockShake(float enemyAttackDirection)
    {
        if (parameters.cameraHead == null) return;
        
       
      
        
        
        
        
        
    }
    
    private void GetAttackDirection(float attackDirection)
    {
        
        switch (attackDirection)
        {
            case 0: 
                rotationDirection = Quaternion.Euler(20f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 1: 
                rotationDirection = Quaternion.Euler(15f, -15, parameters.cameraHead.eulerAngles.z);
                break;
            case 2: 
                rotationDirection = Quaternion.Euler(10f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 3: 
                rotationDirection = Quaternion.Euler(15f, 15, parameters.cameraHead.eulerAngles.z);
                break;
            default:
                break;
        }
    }

    private void GetDodgeDirection(float enemyAttackDirection)
    {
        
        switch (enemyAttackDirection)
        {
            case 0: 
                rotationDirection = Quaternion.Euler(20f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 1: 
                rotationDirection = Quaternion.Euler(20f, -20f, parameters.cameraHead.eulerAngles.z);
                break;
            case 2: 
                rotationDirection = Quaternion.Euler(10f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 3: 
                rotationDirection = Quaternion.Euler(20f, 20f, parameters.cameraHead.eulerAngles.z);
                break;
            default:
                break;
        }
    }

    private void UpdateAttackShake()
    {

        
    }
}