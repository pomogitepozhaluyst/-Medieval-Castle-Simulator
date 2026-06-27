/*using UnityEngine;

public class CombatAnimator : MonoBehaviour
{
    private Animator animator;
    private Parameters parameters;

    void Update()
    {
        // Базовые параметры
        animator.SetFloat("Speed", parameters.currentSpeed);
        animator.SetBool("InCombat", parameters.enemy != null);
        
        // Тип оружия
        animator.SetInteger("WeaponType", (int)parameters.currentWeapon.weaponType);
        
        // Состояния боя
        animator.SetBool("IsAttacking", parameters.isAttack);
        animator.SetInteger("AttackDirection", parameters.weaponPosition);
        
        animator.SetBool("IsBlocking", parameters.isBlock);
        animator.SetInteger("BlockDirection", parameters.weaponPosition);
        
        // Урон
        //animator.SetBool("IsHit", parameters.isHit);
        //animator.SetInteger("HitDirection", parameters.hitDirection);
        
        //animator.SetBool("IsDead", parameters.isDead);
    }
}*/