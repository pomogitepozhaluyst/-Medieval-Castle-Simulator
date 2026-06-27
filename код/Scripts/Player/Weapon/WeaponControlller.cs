using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using System;
using UnityEditor;
using Unity.VisualScripting;

public class WeaponController : MonoBehaviour
{
    [Header("Combat Settings")]
    [SerializeField] private float sensitivityThreshold = 0.7f;
    [SerializeField] private float attackCooldown = 0.5f;
    
    [Header("References")]
    
    private PlayerInput playerInput;
    public Parameters parameters;
    
    private InputAction attackAction;
    private InputAction blockAction;
    private InputAction moveAction;
    private InputAction lookAction;
    
    private bool isWindupButtonHeld = false;
    private float weaponCooldownTimer = 0f; // Раскомментировано

    [System.Serializable]
    public class AttackDirection
    {
        public string name;
        public Vector2 inputDirection;
        public int animationDirection;
    }

    [Header("Attack Directions")]
    public AttackDirection[] attackDirections;

    private void Awake()
    {
        playerInput = GetComponentInParent<PlayerInput>();
        parameters = GetComponentInParent<Parameters>();
        

        if (playerInput != null)
        {
            attackAction = playerInput.actions["Attack"];
            blockAction = playerInput.actions["Block"];
            moveAction = playerInput.actions["Move"];
            lookAction = playerInput.actions["Look"];
            
            attackAction.canceled += StartWindup;
            blockAction.started += OnPerfectBlockPressed;
        }
    }

    private void Start()
    {
        //canAttack = true;
        weaponCooldownTimer = 0f;
    }

    private void OnDestroy()
    {
        if (attackAction != null)
        {
            attackAction.canceled -= StartWindup;
        }
        if (blockAction != null)
        {
            blockAction.started -= OnPerfectBlockPressed;
        }
    }

    private void Update()
    {
        // Обновляем кулдаун атаки
        if (weaponCooldownTimer > 0)
        {
            weaponCooldownTimer -= Time.deltaTime;

        }

           if (weaponCooldownTimer <= 0 && !parameters.isAttacking)
            {
                //canAttack = true;
                // Проверяем буферизованную атаку
                CheckBufferedAttack();
            }
        
        UpdateCombatFromInput();
        UpdateParameters();
    }

    private void OnPerfectBlockPressed(InputAction.CallbackContext context)
    {
        if (!IsInCombat()) return;
        
        // Можно блокировать во время замаха или в idle
        if (!parameters.movementLocked)
        {
            //EditorApplication.isPaused = true;
            if (parameters.enemy != null)
            {
                Parameters enemyParameters = parameters.enemy.GetComponent<Parameters>();
                if (enemyParameters != null && enemyParameters.isWindup)
                {
                    parameters.RotateTowardsEnemy(5f);
                    parameters.isPerfectBlocking = true;
                    parameters.animator.SetBool("isPerfectBlocking", parameters.isPerfectBlocking);
                    //parameters.enemy.GetComponent<Parameters>().isAttackBlocked = true;
                    //parameters.enemyCombatDirection = parameters.enemy.GetComponent<Parameters>().animator.GetFloat("combatDirection");
                    //parameters.animator.SetFloat("enemyCombatDirection", parameters.enemyCombatDirection);
                    if (parameters.isWindup)
                    {
                        CancelWindup();
                        
                    }
                }
            }
        }
    }

    private void StartWindup(InputAction.CallbackContext context)
    {
        if(parameters.HasEnoughStamina(10f)){
            if (parameters.animator.GetBool("isAttacking"))
            {
                //parameters.animator.SetBool("isAttackBuffered", true);
                parameters.BufferAttack(parameters.GetCombatDirectionByVector2(parameters.targetCombatDirection));
                //parameters.RotateTowardsEnemy(20f);
            }
            else{
                isWindupButtonHeld = true;
                parameters.SetWindupState(true); // ПРАВИЛЬНО: isWindup = true
                parameters.movementLocked = false;
                //parameters.RotateTowardsEnemy(20f);
            }
        }
    }


    private void StartWindup()
    {
        parameters.RotateTowardsEnemy(5f);
        //parameters.RotateTowardsEnemy(20f);
        isWindupButtonHeld = true;
        parameters.SetWindupState(true); // ПРАВИЛЬНО: isWindup = true
        //parameters.movementLocked = false;
    }



    private void StartCooldown()
    {
        //canAttack = false;
        weaponCooldownTimer = attackCooldown;
    }

    private void CheckBufferedAttack()
    {
        // Проверяем, есть ли буферизованная атака
        if (parameters.attackBuffered)
        {
            StartWindup();
        }
    }

    private void CancelWindup()
    {
        parameters.SetWindupState(false);
        isWindupButtonHeld = false;
    }

    
    public float axisSwitchThreshold = 0.2f; // Порог переключения между осями

private void UpdateCombatFromInput()
{
    if (!IsInCombat()) return;


    // Обновляем дискретное направление для атаки
    if (parameters.input.look.magnitude > sensitivityThreshold)
    {
        parameters.windUpDirection = FindClosestAttackDirection(parameters.input.look.normalized);
        parameters.targetCombatDirection = attackDirections[(int)parameters.windUpDirection].inputDirection;
    }
    
    // Сохраняем направление в буфер, если есть буферизованная атака
    if (parameters.attackBuffered)
    {
        parameters.BufferAttack(parameters.GetCombatDirectionByVector2(parameters.targetCombatDirection));
    }
}

    private int FindClosestAttackDirection(Vector2 input)
    {
        
        int closestDirection = (int)parameters.windUpDirection;
        float closestDistance = float.MaxValue;

        for (int i = 0; i < attackDirections.Length; i++)
        {
            float distance = Vector2.Distance(attackDirections[(int)parameters.windUpDirection].inputDirection + input, attackDirections[i].inputDirection);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestDirection = i;
            }
        }

        return closestDirection;
    }

    private void UpdateParameters()
    {
        if (parameters == null) return;

        parameters.SetCombatState(IsInCombat());
    }

    private bool IsInCombat() => parameters.enemy != null;
}