using UnityEngine;
using UnityEngine.Animations.Rigging;

[RequireComponent(typeof(Animator))]
public class GenericStableIK : MonoBehaviour
{
    [System.Serializable]
    public class FootData
    {
        public TwoBoneIKConstraint constraint;
        public Transform target;     // IK Target
        public Transform footBone;   // Реальная кость стопы из меша
        [Range(0, 1)] public float weightSpeed = 15f;
    }

    [Header("Настройки стоп")]
    public FootData leftFoot;
    public FootData rightFoot;

    [Header("Параметры луча")]
    public LayerMask groundLayer;
    public float rayOffset = 0.5f;   // Высота начала луча над стопой
    public float footHeight = 0.05f; // Зазор между стопой и полом
    public float maxStep = 0.6f;     // Максимальная высота препятствия


    // ЗОЛОТАЯ ТОЧКА: Кости уже повернуты анимацией, но Rigging еще не сработал
    void LateUpdate()
    {

        ProcessFoot(leftFoot);
        ProcessFoot(rightFoot);

        // Если тебе НЕ НУЖЕН Root Motion (чтобы персонаж не уезжал от анимации), 
        // мы просто вызываем это, но не применяем дельту к transform вручную.
        // Это заставляет Unity считать, что мы обработали движение.
        
    }

    private void ProcessFoot(FootData foot)
    {
        if (foot.constraint == null || foot.target == null || foot.footBone == null) return;

        // Считываем "чистую" позицию стопы прямо сейчас
        Vector3 animFootPos = foot.footBone.position;

        RaycastHit hit;
        // Пускаем луч из чистой позиции вниз
        Vector3 rayOrigin = animFootPos + Vector3.up * rayOffset;

        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, rayOffset + maxStep, groundLayer))
        {
            // Если пол найден, выставляем таргет
            // X и Z берем из анимации, Y из попадания луча
            Vector3 targetPos = new Vector3(animFootPos.x, hit.point.y + footHeight, animFootPos.z);
            
            // Двигаем таргет. Rigging подхватит это значение чуть позже в этом же кадре.
            foot.target.position = targetPos;

            // Вычисляем вращение по нормали поверхности
            Vector3 forward = Vector3.ProjectOnPlane(transform.forward, hit.normal);
            //foot.target.rotation = Quaternion.LookRotation(forward, hit.normal);

            // Управляем весом: если нога в анимации слишком высоко от пола - выключаем IK
            float distanceToGround = animFootPos.y - hit.point.y;
            float targetWeight = (distanceToGround < maxStep) ? 1f : 0f;
            foot.constraint.weight = Mathf.Lerp(foot.constraint.weight, targetWeight, Time.deltaTime * foot.weightSpeed);
        }
        else
        {
            // Если пола нет, плавно убираем влияние IK
            foot.constraint.weight = Mathf.Lerp(foot.constraint.weight, 0f, Time.deltaTime * foot.weightSpeed);
            foot.target.position = animFootPos;
        }
    }
}