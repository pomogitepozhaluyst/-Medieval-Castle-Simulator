using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class IndirectLightingManager : MonoBehaviour
{
    public VolumeProfile profileClear;
    public VolumeProfile profileCloudy;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;
    public DayNightController dayNight;

    private IndirectLightingController _indirectClear;
    private IndirectLightingController _indirectCloudy;
    private IndirectLightingController _indirectRainy;
    private IndirectLightingController _indirectStorm;

[Header("Indirect Lighting Curves (Clear)")]
// Интенсивность рассеянного света (тени)
public AnimationCurve clearDiffuseCurve = new AnimationCurve(
    new Keyframe(0f, 0.15f),   // Ночь: едва подсвеченные тени
    new Keyframe(8f, 1.1f),    // Утро: заполняющий свет
    new Keyframe(12f, 0.85f),  // Полдень: прижимаем GI (noonCorrection), чтобы SSAO работало
    new Keyframe(19f, 1.3f),   // Закат: максимум заполнения от неба
    new Keyframe(24f, 0.15f)
);

// Интенсивность отражений (Sky Reflection)
public AnimationCurve clearReflectionCurve = new AnimationCurve(
    new Keyframe(0f, 0.2f),    
    new Keyframe(12f, 1.0f),   
    new Keyframe(24f, 0.2f)
);


[Header("Indirect Lighting Curves (Cloudy)")]
public AnimationCurve cloudyDiffuseCurve = new AnimationCurve(
    new Keyframe(0f, 0.2f),    // Ночь чуть светлее, чем в Clear (облака отражают свет городов/луны)
    new Keyframe(8f, 1.2f),    // Утро: хорошее заполнение
    new Keyframe(12f, 1.35f),  // Полдень: выше, чем в Clear (рассеянный свет от облаков)
    new Keyframe(19f, 1.1f),   // Закат: мягкое угасание (без экстремального скачка GI)
    new Keyframe(24f, 0.2f)
);

public AnimationCurve cloudyReflectionCurve = new AnimationCurve(
    new Keyframe(0f, 0.25f),    
    new Keyframe(12f, 0.9f),   // Отражения чуть слабее (небо серое, не такое яркое)
    new Keyframe(24f, 0.25f)
);
[Header("Indirect Lighting Curves (Rainy)")]
public AnimationCurve rainyDiffuseCurve = new AnimationCurve(
    new Keyframe(0f, 0.1f),    // Очень темная ночь
    new Keyframe(8f, 0.75f),   // Утро: тени глубокие, небо дает мало света
    new Keyframe(12f, 0.8f),   // Полдень: "прижатый" свет, создающий мрачность
    new Keyframe(19f, 0.65f),  // Вечер: быстрый уход в темноту
    new Keyframe(24f, 0.1f)
);

public AnimationCurve rainyReflectionCurve = new AnimationCurve(
    new Keyframe(0f, 0.4f),    
    new Keyframe(12f, 1.6f),   // МОКРЫЙ ЭФФЕКТ: завышаем отражения
    new Keyframe(19f, 1.2f),   
    new Keyframe(24f, 0.4f)
);
[Header("Indirect Lighting Curves (Storm)")]
public AnimationCurve stormDiffuseCurve = new AnimationCurve(
    new Keyframe(0f, 0.05f),   // Почти полная тьма
    new Keyframe(12f, 0.45f),  // Даже днем тени очень глубокие
    new Keyframe(24f, 0.05f)
);

public AnimationCurve stormReflectionCurve = new AnimationCurve(
    new Keyframe(0f, 0.5f),    
    new Keyframe(12f, 2.0f),   // Эффект "зеркальной" воды от ливня
    new Keyframe(24f, 0.5f)
);

    private void Start() 
    {
        CacheComponents();
    }

    private void OnValidate()
    {
        CacheComponents();
    }

    public void Update()
    {
        CacheComponents();
        float time = dayNight.timeOfDay;
        RefreshLightingClear(time);
        RefreshLightingCloudy(time);
        RefreshLightingRainy(time);
        RefreshLightingStorm(time);
    }

public void RefreshLightingClear(float time)
{
    if (_indirectClear == null) return;

    // Диффузное освещение (GI)
    // Мы используем кривую, которая уже учитывает просадку в полдень
    float finalDiffuse = clearDiffuseCurve.Evaluate(time);
    _indirectClear.indirectDiffuseLightingMultiplier.Override(finalDiffuse);

    // Отражения
    float finalReflection = clearReflectionCurve.Evaluate(time);
    _indirectClear.reflectionLightingMultiplier.Override(finalReflection);
}

public void RefreshLightingCloudy(float time)
{
    if (_indirectCloudy == null) return;
/*
    // Диффузное освещение: делаем тени "воздушными"
    float finalDiffuse = cloudyDiffuseCurve.Evaluate(time);
    _indirectCloudy.indirectDiffuseLightingMultiplier.Override(finalDiffuse);

    // Отражения: чуть приглушаем, чтобы металл не сиял как зеркало под белым небом
    float finalReflection = cloudyReflectionCurve.Evaluate(time);
    _indirectCloudy.reflectionLightingMultiplier.Override(finalReflection);*/
}
public void RefreshLightingRainy(float time)
{
    if (_indirectRainy == null) return;

    // Снижаем общую освещенность теней для ощущения пасмурности
    float finalDiffuse = rainyDiffuseCurve.Evaluate(time);
    _indirectRainy.indirectDiffuseLightingMultiplier.Override(finalDiffuse);

    // Поднимаем множитель отражений, чтобы поверхности "заблестели"
    float finalReflection = rainyReflectionCurve.Evaluate(time);
    _indirectRainy.reflectionLightingMultiplier.Override(finalReflection);
}

public void RefreshLightingStorm(float time)
{
    if (_indirectStorm == null) return;

    _indirectStorm.indirectDiffuseLightingMultiplier.Override(stormDiffuseCurve.Evaluate(time));
    _indirectStorm.reflectionLightingMultiplier.Override(stormReflectionCurve.Evaluate(time));
}

    private void CacheComponents()
    {
        if (profileClear != null) profileClear.TryGet(out _indirectClear);
        if (profileCloudy != null) profileCloudy.TryGet(out _indirectCloudy);
        if (profileRainy != null) profileRainy.TryGet(out _indirectRainy);
        if (profileStormy != null) profileStormy.TryGet(out _indirectStorm);
    }
}