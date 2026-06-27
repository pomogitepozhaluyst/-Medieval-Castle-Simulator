using UnityEngine;
using System.Collections;

public class Enemy : MonoBehaviour
{
    [Header("Enemy Settings")]
    [SerializeField] private float attackCooldown = 2f;
    private float attackTimer = 0f;
    
    [Header("Movement Settings")]
    [SerializeField] private float rotationSpeed = 10f;
    [SerializeField] private float moveSpeed = 2f;
    
    [Header("Combat Settings")]
    [SerializeField] private float minDirectionChangeTime = 1.5f;
    [SerializeField] private float maxDirectionChangeTime = 4f;
    [SerializeField] private float directionChangeChance = 0.6f;
    
    public Parameters parameters;
    public EnemyState currentState = EnemyState.Normal;
    
    private float directionChangeTimer = 0f;
    private float nextDirectionChangeTime = 3f;
    
    private Vector3 currentVelocity;
    private float currentSpeed;
    private int targetDirectionY = 0;
    private int targetDirectionX = 0;
    public float perfectBlockChanche = 0.4f;

    public Vector2 animationMovement;

    public enum EnemyState
    {
        Normal,
        InCombat,
        Dead
    }

    private Vector3 moveDirection = Vector3.zero;
    private float gravity = -9.81f;
    private Vector3 velocity;

    private void Start()
    {
        parameters = GetComponent<Parameters>();
        
        // Добавляем CharacterController если нет
        if (parameters.controller == null)
            parameters.controller = GetComponent<CharacterController>();
        if (parameters.controller == null)
            parameters.controller = gameObject.AddComponent<CharacterController>();
    }

    void EnemyAttackTracker()
    {
        float dist = Vector3.Distance(transform.position, parameters.enemy.transform.position);
        if (dist > 3f) return;

        if (!IsFacingPlayer(0.8f)) return;

        if (currentState != EnemyState.InCombat || 
            parameters.isAttacking || 
            parameters.isWindup || 
            parameters.isPerfectBlocking || 
            parameters.isAttackBlocked || 
            parameters.isDead) return;
           
        if (parameters.enemy.GetComponent<Parameters>().animator.GetBool("isWindup"))
        {
            if (Random.value < perfectBlockChanche)
            {
                Vector3 targetDir = (parameters.enemy.transform.position - transform.position).normalized;
                targetDir.y = 0;
                
                transform.rotation = Quaternion.LookRotation(targetDir) * Quaternion.Euler(0, parameters.animationOffset, 0);
                
                parameters.isPerfectBlocking = true;
            }
        }
    }

    private void Update()
    {
        if (parameters.enemy == null || parameters == null) return;
        if (parameters.currentHealth <= 0) { SetState(EnemyState.Dead); return; }

        UpdateStateMachine();
        UpdateTimers();
        UpdateDirectionChange();
        UpdateAnimationParameters();
        EnemyAttackTracker();
        
        // Движение
        ApplyMovement();

// После всех проверок, в конце Update():
if (parameters.isAttacking || parameters.isWindup || parameters.isPerfectBlocking)
{
    ForceRotateToEnemy(20f);
}

    }

private void ApplyMovement()
{
    if (currentState == EnemyState.Dead) return;
    if (parameters.controller == null) return;
    
    // Гравитация - ограничиваем максимальную скорость падения
    if (parameters.controller.isGrounded && velocity.y < 0)
    {
        velocity.y = -2f; // Маленькое прижатие к земле
    }
    else
    {
        // Добавляем гравитацию, но с лимитом
        velocity.y += gravity * Time.deltaTime;
        if (velocity.y < -15f) velocity.y = -15f; // Не падаем быстрее 15 м/с
    }
    
    // Движение
    bool canMove = !parameters.movementLocked && 
                   !parameters.isWindup && 
                   !parameters.isAttacking && 
                   !parameters.isPerfectBlocking;
    
    Vector3 move = Vector3.zero;
    
    if (canMove && moveDirection != Vector3.zero)
    {
        move = moveDirection.normalized * parameters.baseSpeed;
    }
    
    if (canMove && parameters.enemy != null)
    {
        RotateTowardsEnemy();
    }
    
    move.y = velocity.y;
    parameters.controller.Move(move * Time.deltaTime);
}
    private void RotateTowardsEnemy()
    {
        if (parameters.enemy == null) return;
        
        Vector3 directionToPlayer = (parameters.enemy.transform.position - transform.position).normalized;
        directionToPlayer.y = 0;
        
        if (directionToPlayer.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer) * Quaternion.Euler(0, parameters.animationOffset, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * rotationSpeed);
        }
    }

    private void UpdateStateMachine()
    {   
        if (parameters.enemy != null)
        {
            currentState = EnemyState.InCombat;
        }
        
        switch (currentState)
        {
            case EnemyState.InCombat:
                InCombat();
                break;
            case EnemyState.Dead:
                parameters.SetDeath();
                parameters.movementLocked = true;
                break;
        }
    }

    private Vector3 lastMoveDirection;
    private float decisionTimer = 0f;
    private Vector2 lockedTargetMove = Vector2.zero;
    private float stanceTimer = 0f;
    private bool wasBlockingLastFrame = false;

    void InCombat()
    {
        if (parameters.enemy == null) return;
        
        float distanceToPlayer = Vector3.Distance(transform.position, parameters.enemy.transform.position);
        
        float stopForwardDistance = 1.6f; 
        float criticalBackDistance = 1.2f; 
        
        decisionTimer -= Time.deltaTime;
        stanceTimer -= Time.deltaTime;

        if (wasBlockingLastFrame && !parameters.isPerfectBlocking)
        {
            animationMovement = Vector2.zero;
            lockedTargetMove = Vector2.zero;
            targetDirectionX = 0;
            targetDirectionY = 0;
            decisionTimer = 0.4f; 
        }
        wasBlockingLastFrame = parameters.isPerfectBlocking;

        bool canMove = !parameters.movementLocked && 
                       !parameters.isWindup && 
                       !parameters.isAttacking && 
                       !parameters.isPerfectBlocking;

        if (!canMove)
        {
            lockedTargetMove = Vector2.zero;
            targetDirectionX = 0;
            targetDirectionY = 0;
            decisionTimer = 0.2f;
        }
        else
        {
            if (distanceToPlayer < criticalBackDistance)
            {
                decisionTimer = 0;
                stanceTimer = 0;
            }

            if (decisionTimer <= 0)
            {
                Vector2 newTarget = Vector2.zero;
                float actionThreshold = 1.2f;

                if (distanceToPlayer < criticalBackDistance)
                {
                    newTarget.y = -1f;
                }
                else if (distanceToPlayer > parameters.optimalCombatDistance + actionThreshold)
                {
                    newTarget.y = 1f;
                }
                else
                {
                    if (stanceTimer <= 0)
                    {
                        if (Random.value < 0.5f)
                        {
                            newTarget = Vector2.zero;
                            stanceTimer = Random.Range(1.5f, 3f);
                        }
                        else
                        {
                            float side = (Random.value > 0.5f) ? 1f : -1f;
                            newTarget = new Vector2(side, 0);
                            stanceTimer = Random.Range(1f, 2f);
                        }
                    }
                    else
                    {
                        newTarget = lockedTargetMove;
                    }
                }

                if (distanceToPlayer < stopForwardDistance && newTarget.y > 0)
                {
                    newTarget.y = 0;
                }

                lockedTargetMove = newTarget;
                decisionTimer = (newTarget == Vector2.zero) ? 0.3f : 0.7f;
            }
        }

        animationMovement = Vector2.MoveTowards(animationMovement, lockedTargetMove, Time.deltaTime * 5f);

    // Жесткие значения без плавности
    float finalX = Mathf.Round(lockedTargetMove.x);
    float finalY = Mathf.Round(lockedTargetMove.y);
    
    // Ограничиваем
    finalX = Mathf.Clamp(finalX, -1f, 1f);
    finalY = Mathf.Clamp(finalY, -1f, 1f);
    
    targetDirectionX = (int)finalX;
    targetDirectionY = (int)finalY;
    
    parameters.SetMovement(finalY, targetDirectionY, finalX, targetDirectionX);
    
    if (finalX == 0 && finalY == 0)
        moveDirection = Vector3.zero;
    else
        moveDirection = transform.TransformDirection(new Vector3(finalX, 0, finalY));

        UpdateAnimationParameters();

        if (attackTimer <= 0 && distanceToPlayer <= parameters.optimalCombatDistance && !parameters.enemy.GetComponent<Parameters>().animator.GetBool("isWindup"))
        {
            if (IsAimedAtTarget(0.99f)) 
            {
                parameters.SetWindupState(true);
                attackTimer = attackCooldown;
            }
            else 
            {
                RotateTowardsEnemy();
            }
        }
    }

    private void UpdateDirectionChange()
    {
        if (directionChangeTimer <= nextDirectionChangeTime){
            directionChangeTimer += Time.deltaTime;
        }
        if (currentState != EnemyState.InCombat || parameters.isAttacking || parameters.isPerfectBlocking || parameters.isWindup || parameters.isAttackBlocked) return;
        
        if (directionChangeTimer >= nextDirectionChangeTime)
        {
            if (Random.value <= directionChangeChance)
            {
                if (parameters == null) return;
                int newDirection = Random.Range(0, 4);
                
                while (newDirection == parameters.windUpDirection)
                {
                    newDirection = Random.Range(0, 4);
                }
                parameters.windUpDirection = 0;
                parameters.SetTargetCombatDirectionByFloat(parameters.windUpDirection);
            }
            
            directionChangeTimer = 0f;
            nextDirectionChangeTime = Random.Range(minDirectionChangeTime, maxDirectionChangeTime);
        }
    }

    private void SetState(EnemyState newState)
    {
        if (currentState == newState) return;
        
        switch (currentState)
        {
            case EnemyState.Normal:
                parameters.movementLocked = false;
                break;
            case EnemyState.InCombat:
                parameters.movementLocked = false;
                parameters.SetCombatState(true);
                break;
            case EnemyState.Dead:
                parameters.SetDeath();
                parameters.movementLocked = true;
                break;
        }
    }

    private void UpdateTimers()
    {
        if (attackTimer > 0)
        {
            attackTimer -= Time.deltaTime;
        }
    }

    private bool IsFacingPlayer(float threshold = 0.7f)
    {
        if (parameters.enemy == null) return false;
        
        Vector3 directionToPlayer = (parameters.enemy.transform.position - transform.position).normalized;
        directionToPlayer.y = 0;
        
        float dot = Vector3.Dot(transform.forward, directionToPlayer.normalized);
        return dot > threshold;
    }

    private void ForceRotateToEnemy(float speed = 20f)
{
    if (parameters.enemy == null) return;
    
    Vector3 targetDir = (parameters.enemy.transform.position - transform.position).normalized;
    targetDir.y = 0;
    
    if (targetDir.sqrMagnitude > 0.001f)
    {
        Quaternion targetRotation = Quaternion.LookRotation(targetDir) * Quaternion.Euler(0, parameters.animationOffset, 0);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * speed);
    }
}

    private void UpdateAnimationParameters()
    {
        float currentAnimSpeedY = animationMovement.y;
        float currentAnimSpeedX = animationMovement.x;
        
        parameters.SetMovement(currentAnimSpeedY, targetDirectionY, currentAnimSpeedX, targetDirectionX);
    }

    public bool IsDead() => currentState == EnemyState.Dead;

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position + Vector3.up, transform.forward * 2f);

        if (parameters != null && parameters.enemy != null)
        {
            Gizmos.color = Color.red;
            Vector3 dir = (parameters.enemy.transform.position - transform.position).normalized;
            Gizmos.DrawRay(transform.position + Vector3.up, dir * 2f);
        }
    }

    public bool IsAimedAtTarget(float precision = 0.99f) 
    {
        if (parameters.enemy == null) return false;

        Vector3 targetDir = (parameters.enemy.transform.position - transform.position).normalized;
        targetDir.y = 0;

        Vector3 forward = transform.forward;
        forward.y = 0;

        float dot = Vector3.Dot(forward, targetDir);
        return dot >= precision;
    }
}