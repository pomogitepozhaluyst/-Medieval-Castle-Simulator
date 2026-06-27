/*using UnityEngine;

public class AttackBufferSystem : MonoBehaviour
{
    [Header("Attack Buffer Settings")]
    [SerializeField] private float attackBufferTime = 0.3f;
    
    
    private float attackBufferTimer = 0f;
    private float bufferedAttackDirection = 0;
    public Parameters parameters;

    public void Update()
    {
        if (attackBufferTimer > 0)
        {
            parameters.animator.SetBool("isAttackBuffered", true);
            attackBufferTimer -= Time.deltaTime;
            if (attackBufferTimer <= 0)
            {
                parameters.animator.SetBool("isAttackBuffered", false);
                attackBuffered = false;
            }
        }
    }




}*/