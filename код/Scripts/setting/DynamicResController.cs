using UnityEngine;
using UnityEngine.Rendering;

public class DynamicRes : MonoBehaviour
{
    [Header("FPS Settings")]
    public float targetFPS = 60f;
    public float fpsTolerance = 6f; // Зона покоя (игра не будет дёргаться, если FPS около 54-66)

    [Header("Optimization Settings")]
    public float checkCooldown = 1.5f; // Проверяем FPS не чаще, чем раз в 1.5 секунды!

    // Строго фиксированные шаги разрешения в % (Профили: Качество, Баланс, Производительность)
    private readonly float[] resolutionSteps = { 100f, 82f, 66f, 50f };
    private int currentStepIndex = 0; // Начинаем со 100% (индекс 0)

    private float elapsedTime = 0.0f;
    private float deltaTime = 0.0f;

    void Start()
    {
        // Привязываем функцию-скалер к Unity
        DynamicResolutionHandler.SetDynamicResScaler(SetDynamicResolutionScale, DynamicResScalePolicyType.ReturnsPercentage);
    }

    public float SetDynamicResolutionScale()
    {
        // Считаем стабильный средний FPS
        deltaTime += (Time.unscaledDeltaTime - deltaTime) * 0.05f;
        float currentFPS = 1.0f / deltaTime;

        elapsedTime += Time.deltaTime;

        // Даём DLSS время адаптироваться и проверяем FPS только по истечении коулдауна
        if (elapsedTime >= checkCooldown)
        {
            elapsedTime = 0.0f;

            // Если FPS упал ниже критического порога — понижаем разрешение на ОДИН фиксированный шаг
            if (currentFPS < (targetFPS - fpsTolerance))
            {
                if (currentStepIndex < resolutionSteps.Length - 1)
                {
                    currentStepIndex++;
                    Debug.Log($"[DynamicRes] FPS просел ({currentFPS:F1}). Снижаем разрешение до {resolutionSteps[currentStepIndex]}%");
                }
            }
            // Если FPS с хорошим запасом — поднимаем разрешение обратно
            else if (currentFPS > (targetFPS + fpsTolerance))
            {
                if (currentStepIndex > 0)
                {
                    currentStepIndex--;
                    Debug.Log($"[DynamicRes] FPS в норме ({currentFPS:F1}). Повышаем разрешение до {resolutionSteps[currentStepIndex]}%");
                }
            }
        }

        // Возвращаем строго фиксированный процент
        return resolutionSteps[currentStepIndex];
    }
}