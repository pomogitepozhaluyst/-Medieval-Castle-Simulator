using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class VignetteController : MonoBehaviour
{
    public DayNightController dayNight;

    [Header("Profiles")]
    public VolumeProfile profileClear;
    public VolumeProfile profileCloudy;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;

    // Ссылки на компоненты внутри профилей
    private Vignette _clearVig;
    private Vignette _cloudyVig;
    private Vignette _rainyVig;
    private Vignette _stormVig;

[Header("Vignette Curve (Clear)")]
public AnimationCurve clearVigIntensityCurve = new AnimationCurve(
    new Keyframe(0f, 0.15f),   // Ночь: легкая рамка
    new Keyframe(7f, 0.35f),   // Рассвет: "эффект ослепления" (пик)
    new Keyframe(12f, 0.28f),  // Полдень: стабильная работа линзы
    new Keyframe(19f, 0.35f),  // Закат: снова пик (солнце в глаза)
    new Keyframe(24f, 0.15f)
);
[Header("Vignette Curve (Cloudy)")]
public AnimationCurve cloudyVigIntensityCurve = new AnimationCurve(
    new Keyframe(0f, 0.15f),   // Ночь
    new Keyframe(8f, 0.24f),   // Утро: мягко входим в рабочий день
    new Keyframe(12f, 0.26f),  // Полдень: стабильное удержание внимания на замке
    new Keyframe(17f, 0.24f),  
    new Keyframe(24f, 0.15f)
);

[Header("Vignette Curve (Rainy)")]
public AnimationCurve rainyVigIntensityCurve = new AnimationCurve(
    new Keyframe(0f, 0.25f),   // Ночь: темнее, чем обычно
    new Keyframe(8f, 0.32f),   // Утро: хмурое и тяжелое
    new Keyframe(12f, 0.35f),  // Полдень: ощутимое давление по краям
    new Keyframe(18f, 0.32f),  
    new Keyframe(24f, 0.25f)
);

[Header("Vignette Curve (Storm)")]
public AnimationCurve stormVigIntensityCurve = new AnimationCurve(
    new Keyframe(0f, 0.40f),   // Ночь: почти клаустрофобия
    new Keyframe(12f, 0.45f),  // Полдень: сильное давление
    new Keyframe(24f, 0.40f)
);

    private void OnEnable() => CacheComponents();
    void Start()
    {
        CacheComponents();
    }
    private void CacheComponents()
    {
        if (profileClear != null) profileClear.TryGet(out _clearVig);
        if (profileCloudy != null) profileCloudy.TryGet(out _cloudyVig);
        if (profileRainy != null) profileRainy.TryGet(out _rainyVig);
        if (profileStormy != null) profileStormy.TryGet(out _stormVig);
    }

   public void Update()
    {
        if (dayNight == null) return;
        CacheComponents();
        //RefreshAllSystems();
    }

    private void OnValidate()
    {
            //RefreshAllSystems();
    }
/*
public void RefreshAllSystems()
    {
        float time = dayNight.timeOfDay;

        // Имитируем физическую кривую освещенности (EV).
        // В 12:00 (полдень) — 13.0 EV (очень ярко).
        // В 00:00 (полночь) — 1.5 EV (очень темно).
        // Используем плавный синус для перехода.
        float timeRad = (time - 6f) / 12f * Mathf.PI;
        float simulatedExposure = Mathf.Lerp(1.5f, 13.0f, Mathf.Clamp01(Mathf.Sin(timeRad)));

        UpdateClearVignette(time, simulatedExposure);
        UpdateCloudyVignette(time, simulatedExposure);
        UpdateRainyVignette(time, simulatedExposure);
        UpdateStormVignette(time, simulatedExposure);

    }
*/
void UpdateClearVignette(float time, float currentExposure)
{
    if (_clearVig == null) return;

    _clearVig.mode.Override(VignetteMode.Procedural);
    // Берем базу из кривой — там мы уже настроили "акценты" на 7:00 и 19:00
    float curveBase = clearVigIntensityCurve.Evaluate(time);

    // Учитываем яркость дня (адаптация): 
    // Если день очень яркий (13 EV), виньетка работает на 100% от кривой.
    // Если темно, мы ее чуть-чуть ослабляем.
    float adaptation = Mathf.Lerp(0.7f, 1.0f, currentExposure / 13f);
    
    float finalIntensity = curveBase * adaptation;

    _clearVig.intensity.Override(finalIntensity);
    
    // Остальные параметры
    _clearVig.color.Override(new Color(0.01f, 0.01f, 0.02f, 1f)); 
    _clearVig.smoothness.Override(0.95f); 
    _clearVig.roundness.Override(0.85f); 
}

    // Заглушки для остальных состояний (по аналогии с туманом)
void UpdateCloudyVignette(float time, float currentExposure)
{
    if (_cloudyVig == null) return;

    _cloudyVig.mode.Override(VignetteMode.Procedural);
    
    // Цвет: очень нейтральный темный, почти черный, но с каплей серого #050505
    _cloudyVig.color.Override(new Color(0.02f, 0.02f, 0.02f, 1f)); 

    float curveBase = cloudyVigIntensityCurve.Evaluate(time);

    // Адаптация под экспозицию:
    // Используем твой simulatedExposure. В Cloudy он будет работать 
    // как множитель "зрительного комфорта".
    float adaptation = Mathf.Lerp(0.8f, 1.0f, currentExposure / 13f);
    
    _cloudyVig.intensity.Override(curveBase * adaptation);
    
    // Увеличиваем плавность до 1.0, чтобы виньетка была "невидимой"
    _cloudyVig.smoothness.Override(1.0f); 
    _cloudyVig.roundness.Override(0.85f); 
}

void UpdateRainyVignette(float time, float currentExposure)
{
    if (_rainyVig == null) return;

    _rainyVig.active = true;
    _rainyVig.mode.Override(VignetteMode.Procedural);
    
    // Цвет: чистый черный для максимальной хмурости #000000
    _rainyVig.color.Override(Color.black); 

    float curveBase = rainyVigIntensityCurve.Evaluate(time);

    // В дождь Exposure обычно ниже, поэтому адаптация сделает 
    // виньетку чуть слабее, что мы компенсируем высокой базой в кривой.
    float adaptation = Mathf.Lerp(0.9f, 1.0f, currentExposure / 13f);
    
    _rainyVig.intensity.Override(curveBase * adaptation);
    
    // Делаем края чуть более выраженными (не такими размытыми, как в Cloudy)
    _rainyVig.smoothness.Override(0.85f); 
    _rainyVig.roundness.Override(0.80f); 
}

void UpdateStormVignette(float time, float currentExposure)
{
    if (_stormVig == null) return;

    _stormVig.active = true;
    _stormVig.mode.Override(VignetteMode.Procedural);
    _stormVig.color.Override(Color.black); 

    float curveBase = stormVigIntensityCurve.Evaluate(time);

    // В шторм экспозиция будет самой низкой (около 4-6 EV), 
    // поэтому адаптация будет удерживать виньетку от полного поглощения экрана.
    float adaptation = Mathf.Lerp(0.95f, 1.0f, currentExposure / 13f);
    
    _stormVig.intensity.Override(curveBase * adaptation);
    
    // "Жесткие" настройки для эффекта бури
    _stormVig.smoothness.Override(0.75f); // Края более выражены
    _stormVig.roundness.Override(0.70f);  // Немного "сплюснутая" форма
}
}