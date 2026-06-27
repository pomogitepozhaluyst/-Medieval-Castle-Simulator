/*using UnityEngine;
using System.Collections.Generic;
public class AnimationEventHandler : MonoBehaviour
{
    [SerializeField] private Parameters parameters;
    private Enemy enemy;
    private WeaponController weaponController;

    private void Awake()
    {
        if (parameters == null) parameters = GetComponent<Parameters>();
        enemy = GetComponent<Enemy>();
        weaponController = GetComponent<WeaponController>();
    }

    // === АТАКА ===
    public void OnAttackStart()
    {
        parameters.movementLocked = true;
        parameters.SetWindupState(false);
        if (parameters.combatDirection == 2 && parameters.isAttackBlocked)
        {
          parameters.combatDirection = 3;
        }
        else {
            switch (parameters.combatDirection){
                case 0:
                    parameters.combatDirectionX = 1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                    break;
                case 1:
                    parameters.combatDirectionX = -1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                        break;
                case 2:
                    parameters.combatDirectionX = 1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                    break;
                case 3:
                    parameters.combatDirectionX = 1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                    break;
            } 
        }
        parameters.animator.SetFloat("combatDirectionX", parameters.combatDirectionX);
        parameters.animator.SetFloat("combatDirectionY", parameters.combatDirectionY);
    }
    
    public void OnAttackComplete()
    {
        parameters?.SetAttackState(false);
        if (parameters.combatDirection == 2 && parameters.isAttackBlocked)
        {
          parameters.combatDirection = 3;
        }
        else {
            switch (parameters.combatDirection){
                case 0:
                    parameters.combatDirection = 1f;
                    parameters.combatDirectionX = 1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                    break;
                case 1:
                    parameters.combatDirection = 3f;
                    parameters.combatDirectionX = -1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                        break;
                case 2:
                    parameters.combatDirection = 1f;
                    parameters.combatDirectionX = 1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                    break;
                case 3:
                    parameters.combatDirection = 1f;
                    parameters.combatDirectionX = 1f;
                    parameters.combatDirectionY = 0f;
                    parameters.targetCombatDirection = new Vector2(parameters.combatDirectionX, parameters.combatDirectionY);
                    break;
            } 
        }
        parameters.animator.SetFloat("combatDirectionX", parameters.combatDirectionX);
        parameters.animator.SetFloat("combatDirectionY", parameters.combatDirectionY);
        parameters.animator.SetFloat("combatDirection", parameters.combatDirection);

        parameters.isAttackBlocked = false;

        parameters.movementLocked = false;
        
        // Для врага: завершаем атаку

    }

    public void blockChake()
 {
    parameters.enemy.GetComponent<Parameters>().isAttackBlocked = true;
    parameters.enemy.GetComponent<Enemy>().StartAttack();
  //StartCoroutine(StartEnemyAttack());
 }

 private IEnumerator<UnityEngine.WaitForSeconds> StartEnemyAttack()
{
    yield return new WaitForSeconds(0.1f); 
    parameters.enemy.GetComponent<Enemy>().StartAttack();
    //parameters.enemy.GetComponent<Enemy>().StartAttack();
}

    // === PERFECT BLOCK ===
    public void OnPerfectBlockComplete()
    {
        parameters?.SetPerfectBlockState(false);

        switch (parameters.combatDirection){
            case 0:
                parameters.combatDirection = 1;
                break;
            case 1:
                parameters.combatDirection = 3;
                    break;
            case 2:
                parameters.combatDirection = 1;
                break;
            case 3:
                parameters.combatDirection = 1;
                break;
        } 
    }

}*/