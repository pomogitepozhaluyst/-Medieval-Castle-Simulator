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
        
        //parameters.attackShakeTimer = attackShakeDuration;
       //parameters.isAttackShaking = true;
        
        // Направление ОТДАЧИ - в сторону удара

        //GetAttackDirection(attackDirection);
        
        

        // НЕ перезаписываем originalCameraLocalPosition здесь!
    }

    public void TriggerPerfectBlockShake(float enemyAttackDirection)
    {
        if (parameters.cameraHead == null) return;
        
       // perfectBlockShakeTimer = perfectBlockShakeDuration;
      //  isPerfectBlockShaking = true;
        
        // Направление УХОДА ОТ МЕЧА - противоположное атаке врага
        //GetDodgeDirection(enemyAttackDirection);
        
        // НЕ перезаписываем originalCameraLocalPosition здесь!
    }
    
    private void GetAttackDirection(float attackDirection)
    {
        // ОТДАЧА при атаке - в направлении УДАРА
        switch (attackDirection)
        {
            case 0: // Up - удар вверх, отдача ВВЕРХ
                rotationDirection = Quaternion.Euler(20f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 1: // Right - удар вправо, отдача ВПРАВО
                rotationDirection = Quaternion.Euler(15f, -15, parameters.cameraHead.eulerAngles.z);
                break;
            case 2: // Down - удар вниз, отдача ВНИЗ
                rotationDirection = Quaternion.Euler(10f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 3: // Left - удар влево, отдача ВЛЕВО
                rotationDirection = Quaternion.Euler(15f, 15, parameters.cameraHead.eulerAngles.z);
                break;
            default:
                break;
        }
    }

    private void GetDodgeDirection(float enemyAttackDirection)
    {
        // УХОД ОТ МЕЧА при блоке - противоположно атаке врага
        switch (enemyAttackDirection)
        {
            case 0: // Up - удар вверх, отдача ВВЕРХ
                rotationDirection = Quaternion.Euler(20f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 1: // Right - удар вправо, отдача ВПРАВО
                rotationDirection = Quaternion.Euler(20f, -20f, parameters.cameraHead.eulerAngles.z);
                break;
            case 2: // Down - удар вниз, отдача ВНИЗ
                rotationDirection = Quaternion.Euler(10f, parameters.cameraHead.eulerAngles.y, parameters.cameraHead.eulerAngles.z);
                break;
            case 3: // Left - удар влево, отдача ВЛЕВО
                rotationDirection = Quaternion.Euler(20f, 20f, parameters.cameraHead.eulerAngles.z);
                break;
            default:
                break;
        }
    }

    private void UpdateAttackShake()
    {

        /*if (parameters.attackShakeTimer > 0){
            parameters.attackShakeTimer -= Time.deltaTime;
            //parameters.cameraHead.rotation = Quaternion.Slerp(parameters.cameraHead.rotation, rotationDirection, rotationSpeed*Time.deltaTime);
        }
        else
        {
        parameters.isAttackShaking = false;
        }*/
    }

    private void UpdatePerfectBlockShake()
    {
        if (!isPerfectBlockShaking || parameters.cameraHead == null) return;

        if (perfectBlockShakeTimer > 0)
        {
            float progress = 1f - (perfectBlockShakeTimer / perfectBlockShakeDuration);
            
            float shake = perfectBlockShakeCurve.Evaluate(progress) * perfectBlockShakeIntensity;
            
            // Тряска в направлении УХОДА ОТ МЕЧА
            Vector3 shakeOffset = new Vector3(
                shake * perfectBlockShakeDirection.x,
                shake * perfectBlockShakeDirection.y,
                0
            );
            
            parameters.cameraHead.localPosition = originalCameraLocalPosition + shakeOffset;
            
            perfectBlockShakeTimer -= Time.deltaTime;
        }
        else
        {
            parameters.cameraHead.localPosition = originalCameraLocalPosition;
            isPerfectBlockShaking = false;
        }
    }

    //public bool IsShaking() => parameters.isAttackShaking || isPerfectBlockShaking;
    
    // Метод для принудительного сброса позиции камеры
    public void ResetCameraPosition()
    {
     /*   if (parameters.cameraHead != null)
        {
            parameters.cameraHead.localPosition = originalCameraLocalPosition;
        }
        parameters.isAttackShaking = false;
        isPerfectBlockShaking = false;
        parameters.attackShakeTimer = 0f;
        perfectBlockShakeTimer = 0f;*/
    }
}