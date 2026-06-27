using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class ExposureController : MonoBehaviour
{
    public DayNightController dayNight;
    public VolumeProfile profileClear;
    public VolumeProfile profileOrdinary;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;

    private Exposure _expClear, _expOrdinary, _expRainy, _expStorm;

    [Header("KCD Realism Curve (EV100)")]
// 1. ЯСНО: Максимальный динамический диапазон
private AnimationCurve clearCurve = new AnimationCurve(
    new Keyframe(0f, 1.5f),       // Ночь как в ясную погоду
    new Keyframe(7f, 9.5f),      
    new Keyframe(11f, 10.0f),     
    new Keyframe(13f, 10.3f),     
    new Keyframe(20f, 8.5f),      
    new Keyframe(24f, 1.5f)
);
 AnimationCurve minLimitCurve;
 AnimationCurve maxLimitCurve;
 AnimationCurve compensationCurve;
// 3. ДОЖДЬ: Холодный и тусклый свет
private AnimationCurve rainyCurve = new AnimationCurve(
    new Keyframe(0f, 0.8f),       // Ночь в дождь — очень темная
    new Keyframe(7f, 7.5f),       // Хмурое утро
    new Keyframe(11f, 8.8f),      // 11:00 (Заметно темнее, чем в облачный день)
    new Keyframe(13f, 9.2f),      // Пик (свет «вязкий» и тусклый)
    new Keyframe(20f, 7.0f),      // Ранние сумерки из-за туч
    new Keyframe(24f, 0.8f)
);

// 4. ШТОРМ: Мрачная, давящая атмосфера
private AnimationCurve stormCurve = new AnimationCurve(
    new Keyframe(0f, 0.5f),       // Глухая ночь
    new Keyframe(7f, 6.0f),       // Очень темное утро
    new Keyframe(11f, 7.5f),      // 11:00 (Намного темнее дождя)
    new Keyframe(13f, 8.0f),      // Пик — всё еще очень хмуро
    new Keyframe(20f, 5.0f),      // Почти ночь уже вечером
    new Keyframe(24f, 0.5f)
);
    private void OnEnable() => CacheComponents();
    private void OnValidate() => CacheComponents();

    private void CacheComponents()
    {
        if (profileClear != null ) profileClear.TryGet(out _expClear);
        if (profileOrdinary != null ) profileOrdinary.TryGet(out _expOrdinary);
        if (profileRainy != null) profileRainy.TryGet(out _expRainy);
        if (profileStormy != null) profileStormy.TryGet(out _expStorm);

        clearCurve = new AnimationCurve(
            new Keyframe(0f, 1.5f),       // Ночь как в ясную погоду
            new Keyframe(7f, 9.5f),      
            new Keyframe(11f, 10.0f),     
            new Keyframe(13f, 10.3f),     
            new Keyframe(20f, 8.5f),      
            new Keyframe(24f, 1.5f)
        );
       
// Минимум: насколько темной может стать сцена (открытая диафрагма)
minLimitCurve = new AnimationCurve(
    new Keyframe(0f, -1f),     // глубокая ночь
    new Keyframe(4.5f, 0f),

    new Keyframe(6f, 4f),      // рассвет
    new Keyframe(10f, 9f),     // утро
    new Keyframe(12f, 11f),    // день

    new Keyframe(17f, 10f),
    new Keyframe(20f, 8f),
    //new Keyframe(20.8f, 5f),

    new Keyframe(21f, 4f),   // закат
    new Keyframe(21.5f, -1f),   // закат
    new Keyframe(22f, -1f),

    new Keyframe(24f, -1f)
);

maxLimitCurve = new AnimationCurve(
    new Keyframe(0f, -2f),

    new Keyframe(4.5f, -1f),
    new Keyframe(6f, 8f),

    new Keyframe(10f, 12f),
    new Keyframe(12f, 12.2f),

    new Keyframe(17f, 13f),
    new Keyframe(20f, 11f),
    //new Keyframe(20.8f, 8f),

    new Keyframe(21f, 5f),
    new Keyframe(22f, 1f),

    new Keyframe(24f, 1f)
);

// Компенсация: тонкая настройка
/*compensationCurve = new AnimationCurve(
    new Keyframe(0f, 0.5f),   // Ночью чуть-чуть подтянем яркость для читаемости
    new Keyframe(12f, -0.3f), // В полдень чуть приглушаем, чтобы детали на камне не "звенели"
    new Keyframe(24f, 0.5f)
);*/

        rainyCurve = new AnimationCurve(
            new Keyframe(0f, 0.8f),       // Ночь в дождь — очень темная
            new Keyframe(7f, 7.5f),       // Хмурое утро
            new Keyframe(11f, 8.8f),      // 11:00 (Заметно темнее, чем в облачный день)
            new Keyframe(13f, 9.2f),      // Пик (свет «вязкий» и тусклый)
            new Keyframe(20f, 7.0f),      // Ранние сумерки из-за туч
            new Keyframe(24f, 0.8f)
        );

        stormCurve = new AnimationCurve(
            new Keyframe(0f, 0.5f),       // Глухая ночь
            new Keyframe(7f, 6.0f),       // Очень темное утро
            new Keyframe(11f, 7.5f),      // 11:00 (Намного темнее дождя)
            new Keyframe(13f, 8.0f),      // Пик — всё еще очень хмуро
            new Keyframe(20f, 5.0f),      // Почти ночь уже вечером
            new Keyframe(24f, 0.5f)
        );

    }

    public void Update()
    {
        if (dayNight == null) return;
        CacheComponents();
        float time = dayNight.timeOfDay;

        UpdateClearExposure(time, clearCurve.Evaluate(time));
        UpdateOrdinaryExposure(time);
        UpdateRainyExposure(time, rainyCurve.Evaluate(time));
        //UpdateStormExposure(time, stormCurve.Evaluate(time));
    }

    // 1. ЯСНО (Максимальный контраст)
void UpdateClearExposure(float time, float baseEV)
{
    if (_expClear == null) return;
    _expClear.mode.Override(ExposureMode.AutomaticHistogram);
    
    // 1. ГИСТОГРАММА (Самое важное!)
    // Ставим 10% - 60%. Мы буквально говорим камере: 
    // "Игнорируй все, что ярче 60% (небо). Настраивайся по стенам замка".
    // Это заставит камеру САМУ поднять яркость темных стен.
    _expClear.histogramPercentages.Override(new Vector2(30f, 95f));
    
    // 2. КОМПЕНСАЦИЯ
    // Добавим +0.5. Это "отмоет" камень от серости.
    float noonWeight = GetNoonWeight(time);
    // 3. ЛИМИТЫ
    // Даем камере свободу действий, чтобы она могла сильно высветлять сцену.
    _expClear.limitMin.Override(baseEV - 4.0f); 
    _expClear.limitMax.Override(baseEV + 1.5f); 

    _expClear.compensation.Override(Mathf.Lerp(0.2f, 0.4f, noonWeight)); 

}

void UpdateOrdinaryExposure(float time)
{
    if (_expOrdinary == null) return;

    _expOrdinary.mode.Override(ExposureMode.Automatic);
    
    // Устанавливаем лимиты из кривых
    _expOrdinary.limitMin.Override(minLimitCurve.Evaluate(time));
    _expOrdinary.limitMax.Override(maxLimitCurve.Evaluate(time));
    
    // Устанавливаем компенсацию из кривой
    //_expOrdinary.compensation.Override(compensationCurve.Evaluate(time));
}
    // 3. ПАСМУРНО (Вытягиваем детали из серости)
void UpdateRainyExposure(float time, float baseEV)
{
    if (_expRainy == null) return;
    
    _expRainy.mode.Override(ExposureMode.AutomaticHistogram);
    
    // Сдвигаем гистограмму к темным тонам (15% - 80%).
    // Это заставит камеру игнорировать яркие блики на мокрых камнях.
    _expRainy.histogramPercentages.Override(new Vector2(15f, 80f));
    
    float noonWeight = GetNoonWeight(time);

    // Узкие лимиты, чтобы картинка оставалась стабильно хмурой
    _expRainy.limitMin.Override(baseEV - 2.0f); 
    _expRainy.limitMax.Override(baseEV + 2.0f); 

    // Уходим в отрицательную компенсацию. 
    // -0.3 даст ощущение "тяжелого" неба и сырости.
    _expRainy.compensation.Override(Mathf.Lerp(-0.1f, -0.3f, noonWeight));
    
    // Медленная адаптация (в дождь свет почти не меняется)
    _expRainy.adaptationSpeedDarkToLight.Override(0.4f);
    _expRainy.adaptationSpeedLightToDark.Override(0.4f);
}

    // 4. ШТОРМ (Экстремальная адаптация)
void UpdateStormExposure(float time, float baseEV)
{
    if (_expStorm == null) return;
    
    _expStorm.mode.Override(ExposureMode.AutomaticHistogram);
    
    // Заставляем камеру ориентироваться только на средние тона (25% - 70%). 
    // Всё, что светлее 70%, будет казаться очень ярким на контрасте.
    _expStorm.histogramPercentages.Override(new Vector2(25f, 70f));
    
    float noonWeight = GetNoonWeight(time);

    // Лимиты зажимаем жестко, чтобы не было "авто-подсветки" теней
    _expStorm.limitMin.Override(baseEV - 1.5f); 
    _expStorm.limitMax.Override(baseEV + 3.0f); 

    // Компенсацию в минус. -0.5 даст тот самый эффект "свинцового" неба.
    _expStorm.compensation.Override(Mathf.Lerp(-0.2f, -0.5f, noonWeight));
    
    // Ускоряем адаптацию LightToDark, чтобы после вспышек света 
    // глаз быстро привыкал обратно к темноте.
    _expStorm.adaptationSpeedDarkToLight.Override(0.3f);
    _expStorm.adaptationSpeedLightToDark.Override(1.5f);
}

    private float GetNoonWeight(float time)
    {
        float weight = Mathf.Clamp01(1f - Mathf.Abs(time - 12.5f) / 4.5f);
        return Mathf.SmoothStep(0, 1, weight);
    }
}