using UnityEngine;
using UnityEngine.UI;

public class CharacterStats : MonoBehaviour
{
    [Header("Основные параметры")]
    public Parameters parameters;
    
    [Header("UI элементы")]
    public Slider healthSlider;
    public Slider staminaSlider;
    
    [Header("Автоматическое восстановление")]
    public float autoStopDelay = 0.5f; 
    

    
    void Start()
    {
        InitializeUI();
    }
    
    void InitializeUI()
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = parameters.maxHealth;
            healthSlider.value = parameters.currentHealth;
        }
        
        if (staminaSlider != null)
        {
            staminaSlider.maxValue = parameters.maxStamina;
            staminaSlider.value = parameters.currentStamina;
        }
    }
    
    void Update()
    {
        HandleAutoStopStaminaUsage();
        HandleStaminaRegeneration();
        UpdateUI();
    }
    
    void HandleAutoStopStaminaUsage()
    {
        
        if (parameters.isStaminaBeingUsed && Time.time - parameters.lastStaminaUseTime >= autoStopDelay)
        {
            parameters.isStaminaBeingUsed = false;
        }
    }
    
    void HandleStaminaRegeneration()
    {
        if (parameters.isStaminaBeingUsed)
        {
            return; 
        }
        
        if (Time.time - parameters.lastStaminaUseTime > parameters.staminaRegenDelay)
        {
            if (parameters.currentStamina < parameters.maxStamina)
            {
                parameters.currentStamina += parameters.staminaRegenRate * Time.deltaTime;
                parameters.currentStamina = Mathf.Min(parameters.currentStamina, parameters.maxStamina);
            }
        }
    }
    
    void UpdateUI()
    {
        if (healthSlider != null)
            healthSlider.value = parameters.currentHealth;
        
        if (staminaSlider != null)
            staminaSlider.value = parameters.currentStamina;
    }
    
    
    

    
    public void ForceStopStaminaUsage()
    {
        parameters.isStaminaBeingUsed = false;
    }
}