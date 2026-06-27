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
        
        // Для NPC отключаем управление позицией агентом
        if (parameters.navMeshAgent != null && !isPlayer)
        {
            parameters.navMeshAgent.updatePosition = false;
            parameters.navMeshAgent.updateRotation = false;
        }
    }
    
void OnAnimatorMove()
{
    if (parameters == null || parameters.animator == null) return;
    
    // ROOT MOTION ТОЛЬКО ДЛЯ АТАК И БЛОКОВ
    if (parameters.animator.GetBool("isAttacking") || parameters.animator.GetBool("isPerfectBlocking") || parameters.animator.GetBool("isHit") || parameters.animator.GetBool("isAttackBlocked") || !isPlayer)
    {
        Transform parent = transform.parent;
        if (parent != null)
        {
            CharacterController controller = parent.GetComponent<CharacterController>();
            
            if (controller != null)
            {
                // Получаем дельту перемещения из анимации (только X и Z)
                Vector3 delta = parameters.animator.deltaPosition;
                delta.y = 0; // Убираем вертикаль, чтобы не конфликтовать с гравитацией
                
                // Применяем движение через CharacterController
                controller.Move(delta);
                
                // Вращение от анимации (если нужно)
                // parent.rotation *= parameters.animator.deltaRotation;
            }
        }
    }
}
    void Update()
    {
        /*if (parameters == null) return;
        
        // Для NPC обновляем скорость для аниматора
        if (!isPlayer)
        {
            float currentSpeed = 0f;
            
            if (parameters.navMeshAgent != null && parameters.navMeshAgent.isActiveAndEnabled)
            {
                currentSpeed = parameters.navMeshAgent.velocity.magnitude;
            }
            
            parameters.currentSpeed = currentSpeed;
        }*/
    }
}