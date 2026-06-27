using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class Parameters : MonoBehaviour
{
    public int team;

    [Header("Base References")]
    public Animator animator;
    public CharacterController controller;
    public bool isRunning;
    public bool isShiftRunning;
    public GameObject body;
    public bool lockNeckRotation;
    public Transform upperBody;
    public Transform cameraHead;
    public Transform cameraLook;
    public Transform CameraPosition;
    public PlayerInputManager input;
    public Weapon currentWeapon;
    public List<GameObject> weapons;
    public List<GameObject> arrows;
    public Transform RightHand;
    public Transform LeftHand;
    public bool isWeaponInHand;

    public GameObject enemy;
    public NavMeshAgent navMeshAgent; // ВАЖНОЕ: навигация

    [Header("UI References")]
    public GameObject perfectBlockIndicator;
    public GameObject fightWheel;

    [Header("Perfect Block UI")]
    public bool showPerfectBlockIndicator = false;

    [Header("Movement Settings")]
    public float baseSpeed = 3f;
    public float runSpeed = 6f;
    public float currentSpeed = 0f;
    public bool movementLocked = false;
    public bool isOnStairs = false;
    public bool isOnNavMesh = false; // ВАЖНОЕ: статус навигации
    private Vector3 velocity;
    private float gravity = -9.81f;


    [Header("Combat Settings")]
    public float bowLevel = 20;
    public float strenght = 1f;
    public float currentStamina = 100f;
    public float maxStamina = 100f;
    public float staminaRegenRate = 10f;
    public float staminaRegenDelay = 1f; // Задержка перед восстановлением

    public float weaponBlocked = 0f;
    public float attackDamage = 25f;
    public float attackDistance = 2.5f;


    [Header("Health")]
    public float currentHealth = 100f;
    public float maxHealth = 100f;

    [Header("Camera Settings")]
    public float sensivityX = 2f;
    public float sensivityY = 2f;
    public bool buildingmode = false;
    public GameObject buildingCamera;

    [Header("Combat States")]
    public bool inCombat = false;
    public float windUpDirection = 0;
    public float attackDirection = 0;
    public float enemyCombatDirection = 0;
    public bool isAttacking = false;
    public bool isWindup = false;
    public bool isPerfectBlocking = false;
    public bool isHit = false;
    //public bool isDead = false;
    public int hitDirection = 0;
    public float speedX = 0f;
    public int movementDirectionX = 0;
    public int movementDirectionY = 0;
    public bool isAttackBlocked;
    public Vector2 combatDirectionXY = Vector2.zero;
    public float smoothSpeed = 10f;
    public Vector2 targetCombatDirection = Vector2.zero;
    public bool attackBuffered = false;
    public float bufferedAttackDirection = 0;
    [Header("Retreat Settings")]
    public bool isRetreating = false;
    public Vector3 originalEnemyPosition;

    [Header("Combat Distance Settings")]
    [SerializeField] public float optimalCombatDistance = 1.4f;
    [SerializeField] public float positionTolerance = 0.3f;
    [SerializeField] public float minCombatDistance = 1f;
    [SerializeField] private bool maintainCombatDistance = true;
    public RagdollEnabler ragdollEnabler; 
    public bool isDead;
    public bool isCameraShaking = false;
    public float lastStaminaUseTime = 0f;
    public bool isStaminaBeingUsed = false;
    public float animationOffset;

   // public Rigidbody rb;
    void Start()
    {
        currentSpeed = 0f;
        movementLocked = false;
        animator = body.GetComponent<Animator>();
        // Инициализация NavMeshAgent
        if (navMeshAgent != null)
        {
            isOnNavMesh = navMeshAgent.isOnNavMesh;
        }
    }

public void EquipWeapon(int index)
{
    Transform hand = (int)weapons[index].GetComponent<Weapon>().weaponType > 4? LeftHand : RightHand;

    if (currentWeapon != null)
    {
        Destroy(currentWeapon.gameObject);
        currentWeapon = null;
        return; 
    }

    GameObject newWeaponObject = Instantiate(weapons[index], hand);

    currentWeapon = newWeaponObject.GetComponent<Weapon>();
    currentWeapon.transform.localPosition = currentWeapon.Position;
    currentWeapon.transform.localEulerAngles = currentWeapon.Rotation;
    currentWeapon.humanParameters = this;
}

    public void Move(Vector3 direction)
    {
        if (controller == null) return;
        if (isHit || isAttacking || isPerfectBlocking) return;
        
        // Гравитация
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
        else
            velocity.y += gravity * Time.deltaTime;
        
        // Используем currentSpeed из Parameters
        Vector3 move = direction.normalized * currentSpeed;
        move.y = velocity.y;
        
        controller.Move(move * Time.deltaTime);
    }



 void Update()
    {

        UpdateCombatDirection();
        UpdateAnimatorParameters();
        UpdatePerfectBlockIndicator();

        if (isRunning)
        {
            currentSpeed = runSpeed;
        }
        else
        {
            currentSpeed = baseSpeed;
        }
    }



    void LateUpdate()
    {

        // Обновление таймера блокировки оружия
        if (weaponBlocked > 0f)
        {
            weaponBlocked -= Time.deltaTime;
        }

        // Обновление статуса NavMesh
        if (navMeshAgent != null)
        {
            isOnNavMesh = navMeshAgent.isOnNavMesh;
        }
    }
    
    private void UpdatePerfectBlockIndicator()
    {
        if (perfectBlockIndicator != null)
        {
            perfectBlockIndicator.SetActive(showPerfectBlockIndicator );//&& !isDead);
        }
    }


public void MaintainCombatDistance(Vector3 enemyPosition)
{
    // 1. Базовые проверки
    if (enemy == null || !maintainCombatDistance) return;
    if (controller == null) return;
    if (!isWindup && !isAttacking) return;
    
    float currentDistance = Vector3.Distance(transform.position, enemyPosition);
    
    // 2. ВСЕГДА вычисляем движение, даже если оно равно нулю
    Vector3 move = Vector3.zero;
    
    // Если дистанция отличается от идеальной
    if (Mathf.Abs(currentDistance - attackDistance) > positionTolerance)
    {
        Vector3 toEnemy = (enemyPosition - transform.position).normalized;
        toEnemy.y = 0;
        
        // Если мы слишком далеко - приближаемся
        if (currentDistance > attackDistance)
        {
            move = toEnemy * baseSpeed * Time.deltaTime;
        }
        // Если мы слишком близко - отдаляемся
        else if (currentDistance < attackDistance)
        {
            move = -toEnemy * baseSpeed * Time.deltaTime;
        }
    }
    
    // 3. ПРИМЕНЯЕМ ДВИЖЕНИЕ ВСЕГДА (даже если Vector3.zero)
    move.y = controller.velocity.y; // Сохраняем гравитацию
    controller.Move(move);
}


    /*
    public void MaintainCombatDistance(Vector3 enemyPosition)
    {
        if (enemy == null || !maintainCombatDistance) return;
        
        // Отодвигаем только того, кто атакует или в замахе
        if (!isWindup && !isAttacking) return;
        
        float currentDistance = Vector3.Distance(transform.position, enemyPosition);
        
        // Если расстояние БОЛЬШЕ оптимального - ничего не делаем
        if (currentDistance >= optimalCombatDistance) return;
        
        // Если расстояние МЕНЬШЕ оптимального - отдаляемся
        float distanceDiff = currentDistance - optimalCombatDistance;
        
        // positionTolerance теперь работает только в одну сторону
        if (distanceDiff < -positionTolerance) // Отрицательное значение = слишком близко
        {
            Vector3 toEnemy = (enemyPosition - transform.position).normalized;
            Vector3 optimalPosition = enemyPosition - toEnemy * optimalCombatDistance;
            
            transform.position = Vector3.MoveTowards(transform.position, optimalPosition, baseSpeed * Time.deltaTime);
        }
    }*/

    private void UpdateAnimatorParameters()
    {
        if (animator == null || !animator.transform.gameObject.activeInHierarchy) 
        {
            return;
        }
        // ОТЛАДКА - что передается в аниматор
        // === ПАРАМЕТРЫ ДВИЖЕНИЯ ===
        animator.SetFloat("speedY", currentSpeed);
        animator.SetFloat("speedX", speedX);
        animator.SetInteger("Y", movementDirectionY);
        animator.SetInteger("X", movementDirectionX);
        animator.SetFloat("stamina", currentStamina/maxStamina);
        animator.SetFloat("bowLevel", bowLevel/20);

        // === СОСТОЯНИЯ БОЯ ===
        animator.SetBool("inCombat", inCombat);
        
        // Тип оружия
        int weaponTypeValue = 0;
        if (currentWeapon != null)
        {
            weaponTypeValue = (int)currentWeapon.weaponType;
        }
        animator.SetInteger("weaponType", weaponTypeValue);
        
        animator.SetFloat("combatDirectionX", combatDirectionXY.x);
        animator.SetFloat("combatDirectionY", combatDirectionXY.y);
        
        if (/*!isAttacking && */!isPerfectBlocking && !isWindup /*&& !isAttackBlocked*/){
            animator.SetFloat("windUpDirection", windUpDirection);
            //animator.SetFloat("attackDirection", attackDirection);
        }

        if (enemy != null){
            enemyCombatDirection = enemy.GetComponent<Parameters>().animator.GetFloat("attackDirection");
            animator.SetFloat("enemyCombatDirection", enemyCombatDirection);
            animator.SetBool("isEnemyIsAttacking", enemy.GetComponent<Parameters>().animator.GetBool("isAttacking") || enemy.GetComponent<Parameters>().animator.GetBool("isAttackBlocked"));
            //if (animator.GetBool("isEnemyIsAttacking")){//(enemy.GetComponent<Parameters>().animator.GetBool("isAttacking") || enemy.GetComponent<Parameters>().animator.GetBool("isAttackBlocked")){
                animator.SetBool("isPerfectBlocking", isPerfectBlocking);
            //}
            //else
            //{
            //    animator.SetBool("isPerfectBlocking", false);
            //}
        }

        // Атака и блок
        animator.SetBool("isWindup", isWindup);

        //animator.SetBool("isAttacking", isAttacking);

        //animator.SetBool("isAttackBlocked", isAttackBlocked);
        animator.SetBool("isHit", isHit);
        animator.SetBool("isRunning", isRunning);
        animator.SetBool("isWeaponInHand", currentWeapon != null);
        
    }

    private void UpdateCombatDirection()
    {
    //   if (!movementLocked)
    // {
            combatDirectionXY = Vector2.MoveTowards(
                combatDirectionXY,
                targetCombatDirection,
                smoothSpeed * Time.deltaTime
            );
        //}
    }


    public void SetTargetCombatDirectionByFloat(float direction)
    {
            if (direction == 0)
            {
                targetCombatDirection = new Vector2(0f, 1f);
            }
            else if (direction == 1)
            {
                targetCombatDirection = new Vector2(1f, 0f);
            }
            else if (direction == 2)
            {
                targetCombatDirection = new Vector2(0.8f, -1f);
            }
            else if (direction == 3)
            {
                targetCombatDirection = new Vector2(-0.8f, -1f);
            }
            else if (direction == 4)
            {
                targetCombatDirection = new Vector2(-1f, 0f);
            }
    }
    public float GetCombatDirectionByVector2(Vector2 direction)
    {
            if (direction == new Vector2(0f, 1f))
            {
                return 0f;
            }
            else if (direction == new Vector2(1f, 0f))
            {
                return 1f;
            }
            else if (direction == new Vector2(0.8f, -1f))
            {
                return 2f;
            }
            else if (direction == new Vector2(-0.8f, -1f))
            {
                return 3f;
            }
            else if (direction == new Vector2(-1f, 0f))
            {
                return 4f;
            }
            return 0f;
    }

    public void Heal(float amount)
    {
        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }

    public void SetDeath()
    {
        if (isDead) return;
        isDead = true;

        if (ragdollEnabler == null) return;
        GetComponent<Rigidbody>().isKinematic = true;
        ragdollEnabler.EnableBonePhysics();
        // 1. Меч просто отсоединяем
        if (currentWeapon != null)
        {
            currentWeapon.gameObject.GetComponent<Rigidbody>().isKinematic = false;
            currentWeapon.GetComponent<WeaponDamage>().weaponCollider.isTrigger = false;
            currentWeapon.transform.parent = null;
            currentWeapon.GetComponent<WeaponDamage>().enabled = false;
        }
        GetComponent<Collider>().enabled = false;
        // 4. Отключаем аниматор и навигацию
        if (animator != null) animator.enabled = false;
        if (navMeshAgent != null) navMeshAgent.enabled = false;
        this.enabled = false;
    }

    public void RestoreStamina(float amount)
    {
        currentStamina += amount;
        currentStamina = Mathf.Min(currentStamina, maxStamina);
    }

    public bool HasEnoughStamina(float requiredAmount)
    {
        return currentStamina >= requiredAmount;
    }

    public void UseStamina(float amount)
    {
        // Начинаем использовать стамину
        isStaminaBeingUsed = true;
        lastStaminaUseTime = Time.time;
        
        // Расходуем стамину
        currentStamina -= amount;
        currentStamina = Mathf.Max(currentStamina, 0);
    }
    
    

    // === PUBLIC МЕТОДЫ ДЛЯ УПРАВЛЕНИЯ СОСТОЯНИЯМИ ===
    public void TakeDamage(float damage, float hitDirection = 0f)
    {
        if (animator.GetBool("isPerfectBlocking")) return;
        
        currentHealth -= damage;
                
        if (currentHealth <= 0)
        {
            currentHealth = 0;
            SetDeath();
            return;
        }
        // Устанавливаем состояние попадания
        isHit = true;
        isAttacking = false;
        isPerfectBlocking = false;
        isAttackBlocked = false;
        attackBuffered = false;
        isWindup = false;
        animator.SetBool("isWindup", false);
        animator.SetBool("isAttacking", false);
        animator.SetBool("isPerfectBlocking", false);
        animator.SetBool("isAttackBlocked", false);
        animator.SetBool("isAttackBuffered", false);
        // Передаем в аниматор
        animator.SetFloat("hitDirection", hitDirection);
        animator.SetBool("isHit", true);
        //if (health <= 0) SetDeath();
    }


    public void SetMovement(float speedY, int directionY, float horizontalSpeed = 0f, int directionX = 0)
    {
        currentSpeed = speedY;
        movementDirectionY = directionY;
        speedX = horizontalSpeed;
        movementDirectionX = directionX;
        
        // ОТЛАДКА - что реально сохраняется в Parameters
    }

    public void SetCombatState(bool combat)
    {
        inCombat = combat;
        
        // Скрываем индикатор при выходе из боя
        if (!combat)
        {
            showPerfectBlockIndicator = false;
        }
    }

    public void SetWindupState(bool windup)
    {
        isWindup = windup;
        showPerfectBlockIndicator = windup;
    }

    


    
    public void BufferAttack(float attackDirection)
    {
        attackBuffered = true;
        bufferedAttackDirection = attackDirection;
    }

    public void ClearBuffer() {
        attackBuffered = false;
        animator.SetBool("isAttackBuffered", false);
    }


    public void UpdateAttackDirection()
    {
       /* if (combatDirection == 2 && isAttackBlocked)
        {
            combatDirection = 3;
        }*/
        
        // Начало атаки
        switch (windUpDirection)
        {
            case 0: // Вверх
                targetCombatDirection = new Vector2(-1f, -1f);
                windUpDirection = 3f;
                break;
            case 1: // Вправо
                targetCombatDirection = new Vector2(-1f, -1f);
                windUpDirection = 3f;
                break;
            case 2: // нижний правый
                targetCombatDirection = new Vector2(-1f, 0f);
                windUpDirection = 4f;
                break;
            case 3: // нижний левый
                targetCombatDirection = new Vector2(1f, 0f);
                windUpDirection = 1f;
                break;

            case 4: // левый
                targetCombatDirection = new Vector2(1f, -1f);
                windUpDirection = 2f;
            break;
        }
    }

    public void UpdateBlockDirection(int enemyAttackDirection)
    {
        // Начало атаки
       /* switch (enemyCombatDirection)
        {
            case 0: // Вверх
                targetCombatDirection = new Vector2(1f, 0f);
                combatDirection = 3f;
                break;
            case 1: // Вправо
                targetCombatDirection = new Vector2(0f, 1f);
                combatDirection = 0;
                break;
            case 2: // Вниз
                targetCombatDirection = new Vector2(1f, 0f);
                combatDirection = 1f;
                break;
            case 3: // Влево
                targetCombatDirection = new Vector2(-1f, 0f);
                combatDirection = 3f;
                break;
        }*/
        switch (enemyAttackDirection)
        {
            case 0: // Вверх
                targetCombatDirection = new Vector2(1f, 0f);
                windUpDirection = 1f;
                break;
            case 1: // Вправо
                targetCombatDirection = new Vector2(-1f, 0f);
                windUpDirection = 4f;
                break;
            case 2: // нижний правый
                targetCombatDirection = new Vector2(1f, 0f);
                windUpDirection = 1f;
                break;
            case 3: // нижний левый
                targetCombatDirection = new Vector2(-1f, 0f);
                windUpDirection = 4f;
                break;

            case 4: // левый
                targetCombatDirection = new Vector2(1f, 0f);
                windUpDirection = 1f;
            break;
        }
        
    }

    public Transform modelRootBone;
public void RotateTowardsEnemy(float rotationSpeed)
{
    if (enemy == null || controller == null) return;
    
    Vector3 directionToPlayer = (enemy.transform.position - transform.position).normalized;
    directionToPlayer.y = 0;

    if (directionToPlayer.sqrMagnitude > 0.001f)
    {
        Quaternion targetRotation = Quaternion.LookRotation(directionToPlayer) * Quaternion.Euler(0, animationOffset, 0);
        
        // Поворачиваем корпус (через transform, т.к. CharacterController не имеет MoveRotation)
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, 
            targetRotation, 
            rotationSpeed * Time.deltaTime // Time.deltaTime вместо fixedDeltaTime
        );
    }
}
}