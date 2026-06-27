/*using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    [Header("Stamina Settings")]
    [SerializeField] private float attackStaminaCost = 15f;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float staminaRecoveryRate = 10f;
    
    public Parameters parameters;
    private float currentStamina;

    public void Initialize()
    {
        currentStamina = maxStamina;
        parameters.maxStamina = maxStamina;
        parameters.stamina = currentStamina;
    }

    public void UpdateSystem()
    {
        UpdateStamina();
    }

    public void ConsumeStaminaForAttack()
    {
        ConsumeStamina(attackStaminaCost);
    }

    public void ConsumeStamina(float amount)
    {
        currentStamina -= amount;
        currentStamina = Mathf.Max(0, currentStamina);
        parameters.stamina = currentStamina;
    }

    private void UpdateStamina()
    {
        if (currentStamina < maxStamina)
        {
            currentStamina += staminaRecoveryRate * Time.deltaTime;
            currentStamina = Mathf.Min(currentStamina, maxStamina);
            parameters.stamina = currentStamina;
        }
    }

    public bool HasStaminaForAttack() => currentStamina >= attackStaminaCost;
    public float GetCurrentStamina() => currentStamina;
    public float GetMaxStamina() => maxStamina;
}*/