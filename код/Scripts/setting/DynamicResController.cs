using UnityEngine;
using UnityEngine.Rendering;

public class DynamicRes : MonoBehaviour
{
    [Header("FPS Settings")]
    public float targetFPS = 60f;
    public float fpsTolerance = 6f; 

    [Header("Optimization Settings")]
    public float checkCooldown = 1.5f; 

    
    private readonly float[] resolutionSteps = { 100f, 82f, 66f, 50f };
    private int currentStepIndex = 0; 

    private float elapsedTime = 0.0f;
    private float deltaTime = 0.0f;

    void Start()
    {
        
        DynamicResolutionHandler.SetDynamicResScaler(SetDynamicResolutionScale, DynamicResScalePolicyType.ReturnsPercentage);
    }

    public float SetDynamicResolutionScale()
    {
        
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.05f;
        float currentFPS = 1.0f / deltaTime;

        elapsedTime += Time.deltaTime;

        
        if (elapsedTime >= checkCooldown)
        {
            elapsedTime = 0.0f;

            
            if (currentFPS < (targetFPS - fpsTolerance))
            {
                if (currentStepIndex < resolutionSteps.Length - 1)
                {
                    currentStepIndex++;
                    Debug.Log($"[DynamicRes] FPS просел ({currentFPS:F1}). Снижаем разрешение до {resolutionSteps[currentStepIndex]}%");
                }
            }
            
            else if (currentFPS > (targetFPS + fpsTolerance))
            {
                if (currentStepIndex > 0)
                {
                    currentStepIndex--;
                    Debug.Log($"[DynamicRes] FPS в норме ({currentFPS:F1}). Повышаем разрешение до {resolutionSteps[currentStepIndex]}%");
                }
            }
        }

        
        return resolutionSteps[currentStepIndex];
    }
}