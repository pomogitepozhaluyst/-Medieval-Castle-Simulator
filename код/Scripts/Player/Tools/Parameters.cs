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
    public NavMeshAgent navMeshAgent; 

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
    public bool isOnNavMesh = false; 
    private Vector3 velocity;
    private float gravity = -9.81f;


    [Header("Combat Settings")]
    public float bowLevel = 20;
    public float strenght = 1f;
    public float currentStamina = 100f;
    public float maxStamina = 100f;
    public float staminaRegenRate = 10f;
    public float staminaRegenDelay = 1f; 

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

   
    void Start()
    {
        currentSpeed = 0f;
        movementLocked = false;
        animator = body.GetComponent<Animator>();
        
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
        
        
        if (controller.isGrounded && velocity.y < 0)
            velocity.y = -2f;
        else
            velocity.y += gravity * Time.deltaTime;
        
        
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

        
        if (weaponBlocked > 0f)
        {
            weaponBlocked -= Time.deltaTime;
        }

        
        if (navMeshAgent != null)
        {
            isOnNavMesh = navMeshAgent.isOnNavMesh;
        }
    }
    
    private void UpdatePerfectBlockIndicator()
    {
        if (perfectBlockIndicator != null)
        {
            perfectBlockIndicator.SetActive(showPerfectBlockIndicator );
        }
    }


public void MaintainCombatDistance(Vector3 enemyPosition)
{
    
    if (enemy == null || !maintainCombatDistance) return;
    if (controller == null) return;
    if (!isWindup && !isAttacking) return;
    
    float currentDistance = Vector3.Distance(transform.position, enemyPosition);
    
    
    Vector3 move = Vector3.zero;
    
    
    if (Mathf.Abs(currentDistance - attackDistance) > positionTolerance)
    {
        Vector3 toEnemy = (enemyPosition - transform.position).normalized;
        toEnemy.y = 0;
        
        
        if (currentDistance > attackDistance)
        {
            move = toEnemy * baseSpeed * Time.deltaTime;
        }
        
        else if (currentDistance < attackDistance)
        {
            move = -toEnemy * baseSpeed * Time.deltaTime;
        }
    }
    
    
    move.y = controller.velocity.y; 
    controller.Move(move);
}


    
        switch (enemyAttackDirection)
        {
            case 0: 
                targetCombatDirection = new Vector2(1f, 0f);
                windUpDirection = 1f;
                break;
            case 1: 
                targetCombatDirection = new Vector2(-1f, 0f);
                windUpDirection = 4f;
                break;
            case 2: 
                targetCombatDirection = new Vector2(1f, 0f);
                windUpDirection = 1f;
                break;
            case 3: 
                targetCombatDirection = new Vector2(-1f, 0f);
                windUpDirection = 4f;
                break;

            case 4: 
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
        
        
        transform.rotation = Quaternion.RotateTowards(
            transform.rotation, 
            targetRotation, 
            rotationSpeed * Time.deltaTime 
        );
    }
}
}