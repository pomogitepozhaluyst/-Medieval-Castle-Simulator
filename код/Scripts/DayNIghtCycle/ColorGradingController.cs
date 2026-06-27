using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class ColorGradingController : MonoBehaviour
{
    public VolumeProfile profileClear;
    public VolumeProfile profileOrdinary;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;

    public DayNightController dayNight;
    private WhiteBalance _whiteBalanceClear;
    private WhiteBalance _whiteBalanceOrdinary;
    private WhiteBalance _whiteBalanceRainy;
    private WhiteBalance _whiteBalanceStorm;
    private ColorAdjustments _colorAdjustmentsClear;
    private ColorAdjustments _colorAdjustmentsOrdinary;
    private ColorAdjustments _colorAdjustmentsRainy;
    private ColorAdjustments _colorAdjustmentsStorm;


[Header("Clear Color Grading")]
public AnimationCurve clearTempCurve = new AnimationCurve(
    new Keyframe(0f, 35f),    // 00:00 - Холодная синяя ночь
    new Keyframe(6f, 20f),    // 06:00 - Холодный предрассвет
    new Keyframe(7.5f, -20f), // 07:30 - ТЕПЛЫЙ рассвет (Золото пошло)
    new Keyframe(12f, 5f),    // 12:00 - Нейтральный день (как на скрине)
    new Keyframe(19f, -45f),  // 19:00 - ГЛУБОКОЕ ЗОЛОТО (Пик заката)
    new Keyframe(21f, 15f),   // 21:00 - Остывание неба
    new Keyframe(24f, 35f)
);

public AnimationCurve clearSatCurve = new AnimationCurve(
    new Keyframe(0f, -40f),   // Ночь: Почти ч/б
    new Keyframe(7f, 10f),    // Утро: Сочные цвета
    new Keyframe(12f, 8f),    // День: Натурально (чуть меньше, чем утром)
    new Keyframe(19f, 25f),   // Закат: Максимальный сок
    new Keyframe(22f, -30f)
);

public AnimationCurve clearContrastCurve = new AnimationCurve(
    new Keyframe(0f, 10f),    // Ночь: Мягкие тени
    new Keyframe(12f, 30f),   // Полдень: Жесткий "звенящий" контраст
    new Keyframe(19f, 20f),   // Закат: Мягкий свет
    new Keyframe(24f, 10f)
);

[Header("Cloudy Color Grading")]
 AnimationCurve ordinaryTempCurve;

 AnimationCurve ordinaryTintCurve;

 AnimationCurve ordinarySatCurve;

 AnimationCurve ordinaryContrastCurve;

 AnimationCurve ordinaryExposureCurve;

 Gradient ordinaryFilterGradient;

[Header("Rainy Color Grading")]
 AnimationCurve rainyTempCurve = new AnimationCurve(
    new Keyframe(0f, 35f),    // Ночь: глубокий синий
    new Keyframe(7f, 15f),    // Утро: холодное, без намека на солнце
    new Keyframe(12f, 10f),   // Полдень: стабильный холодный свет
    new Keyframe(19f, 5f),    // Закат: тепло едва пробивается (почти незаметно)
    new Keyframe(22f, 25f)    // Вечер: быстрый уход в синеву
);

 AnimationCurve rainySatCurve = new AnimationCurve(
    new Keyframe(0f, -45f),   // Ночь: почти монохром
    new Keyframe(7f, -15f),   // Утро: приглушенные цвета
    new Keyframe(12f, -10f),  // День: спокойные, "мокрые" тона
    new Keyframe(19f, -5f),   // Закат: чуть-чуть цвета на горизонте
    new Keyframe(22f, -30f)
);

 AnimationCurve rainyContrastCurve = new AnimationCurve(
    new Keyframe(0f, 5f),     
    new Keyframe(12f, 15f),   // Контраст ниже среднего, чтобы не было жестких теней
    new Keyframe(19f, 10f),    
    new Keyframe(24f, 5f)
);

[Header("Storm Color Grading")]
 AnimationCurve stormTempCurve = new AnimationCurve(
    new Keyframe(0f, 45f),    // Глухая, ледяная ночь
    new Keyframe(7f, 25f),    // Очень холодное, темное утро
    new Keyframe(12f, 15f),   // Полдень: "стальной" свет
    new Keyframe(19f, 10f),   // Вечер: никакого золота, только серость
    new Keyframe(22f, 35f)
);

 AnimationCurve stormSatCurve = new AnimationCurve(
    new Keyframe(0f, -60f),   // Ночь: почти Ч/Б
    new Keyframe(7f, -35f),   // Утро: очень блекло
    new Keyframe(12f, -25f),  // День: вымытые цвета
    new Keyframe(19f, -20f),  
    new Keyframe(22f, -50f)
);

 AnimationCurve stormContrastCurve = new AnimationCurve(
    new Keyframe(0f, 15f),     
    new Keyframe(12f, 35f),   // Высокий контраст! Шторм должен быть "резким"
    new Keyframe(19f, 25f),    
    new Keyframe(24f, 15f)
);


    private void OnEnable() => CacheComponents();
    private void OnValidate() => UpdateAll();
    void Start()
    {
        CacheComponents();
    }
    private void CacheComponents()
    {
        if (profileClear != null) profileClear.TryGet(out _whiteBalanceClear);
        if (profileOrdinary != null) profileOrdinary.TryGet(out _whiteBalanceOrdinary);
        if (profileRainy != null) profileRainy.TryGet(out _whiteBalanceRainy);
        if (profileStormy != null) profileStormy.TryGet(out _whiteBalanceStorm);

        if (profileClear != null) profileClear.TryGet(out _colorAdjustmentsClear);
        if (profileOrdinary != null) profileOrdinary.TryGet(out _colorAdjustmentsOrdinary);
        if (profileRainy != null) profileRainy.TryGet(out _colorAdjustmentsRainy);
        if (profileStormy != null) profileStormy.TryGet(out _colorAdjustmentsStorm);

        // Температура (относительная к твоему солнцу)
        ordinaryTempCurve = new AnimationCurve(
            new Keyframe(4f, -20f), 
            new Keyframe(7f, -13f),  // Сделаем утро еще чуть холоднее
            new Keyframe(12f, -5f),   
            new Keyframe(17f, 5f),   
            new Keyframe(19.5f, -15f), // БЫЛО 22. Ставим 15, чтобы не "жарило"
            new Keyframe(22f, -5f)
        );

        ordinaryTintCurve = new AnimationCurve(
            new Keyframe(7f, -2f),   // Утром чуть в зеленцу (свежесть травы)
            new Keyframe(12f, 0f),   
            new Keyframe(20f, 10f)   // На закате в мадженту для мягкости неба
        );
        // Сатурация: уходим от глубокого минуса, даем цвету проявиться
        // Насыщенность: чуть прибираем днем, чтобы не было "мультика", и даем на закате
        ordinarySatCurve = new AnimationCurve(
            new Keyframe(7f, -9f), 
            new Keyframe(12f, -10f), // Днем KCD суров
            new Keyframe(19f, -2f), // ВАЖНО: снижаем насыщенность в пик солнца
            new Keyframe(21f, 0f),   // Даем цвет только когда солнце скрылось
            new Keyframe(23f, 0f)
        );

        ordinaryContrastCurve = new AnimationCurve(
            new Keyframe(7f, -6f),    
            new Keyframe(12f, 20f),  // Жесткий дневной свет //25
            new Keyframe(19f, 7f),  // Держим контраст вечером, чтобы тени не плыли 15
            new Keyframe(22f, 5f) // 10
        );
        // Post Exposure: Доводка яркости после всех расчетов света.
        // Оставь этот вариант, он лучше передает "сочность" заката
        ordinaryExposureCurve = new AnimationCurve(
            new Keyframe(0f, -1.2f), 
            new Keyframe(7f, 0.3f),   
            new Keyframe(12f, 0.15f), 
            new Keyframe(19f, -0.1f), // Слегка притемняем в 19:00, чтобы сбить яркость
            new Keyframe(21f, -0.1f)
        );
        ordinaryFilterGradient = new Gradient();
        // Исправленный градиент (используем твои Hex)
        ordinaryFilterGradient.SetKeys(
            new GradientColorKey[] {
                new(new Color32(186, 198, 255, 255), 0.15f), 
                new(new Color32(245, 250, 255, 255), 0.30f), 
                new(new Color32(255, 255, 255, 255), 0.50f), // День
                new(new Color32(255, 250, 240, 255), 0.75f), // #FFFAF0 - Вечер (18:00)
                new(new Color32(255, 250, 240, 255), 0.88f), // rgb(255, 251, 242) - Закат (20:00)
                new(new Color32(186, 198, 255, 255), 1.0f)// rgb(186, 198, 255) - Закат (20:00)
            },
            new GradientAlphaKey[] { new(1.0f, 0.0f), new(1.0f, 1.0f) }
        );
    }

    private void Update()
    {
        if (Application.isPlaying) UpdateAll();
    }

    public void UpdateAll()
    {
        
        if (dayNight == null) return;
        CacheComponents();
        float time = dayNight.timeOfDay;
        // Нормализованное время солнца (1 в полдень, 0 на горизонте)
/*
        UpdateClearColorGrading(time);
        UpdateOrdinaryColorGrading(time);
        UpdateRainyColorGrading(time);
        UpdateStormColorGrading(time);*/
        //UpdateColorAdjustments(sunHeight);
    }



    // 2. WHITE BALANCE: Отвечает за "тепло" и "холод"
private void UpdateClearColorGrading(float time)
{
    if (_whiteBalanceClear == null || _colorAdjustmentsClear == null) return;

    // Температура
    _whiteBalanceClear.temperature.Override(clearTempCurve.Evaluate(time));
    
    // Тинт -10 уберет лишнюю зелень из теней, делая их "кинематографично-пурпурными"
    _whiteBalanceClear.tint.Override(-10f);

    // Насыщенность
    _colorAdjustmentsClear.saturation.Override(clearSatCurve.Evaluate(time));

    // Контраст
    _colorAdjustmentsClear.contrast.Override(clearContrastCurve.Evaluate(time));
}
private void UpdateOrdinaryColorGrading(float time)
{
    if (_whiteBalanceOrdinary == null || _colorAdjustmentsOrdinary == null) return;

    //whiteBalanceOrdinary.temperature.Override(ordinaryTempCurve.Evaluate(time));
    //_whiteBalanceOrdinary.tint.Override(ordinaryTintCurve.Evaluate(time));
    _colorAdjustmentsOrdinary.saturation.Override(ordinarySatCurve.Evaluate(time));
    _colorAdjustmentsOrdinary.contrast.Override(ordinaryContrastCurve.Evaluate(time));

    //_colorAdjustmentsOrdinary.colorFilter.Override(ordinaryFilterGradient.Evaluate(time / 24f));

    //_colorAdjustmentsOrdinary.postExposure.Override(ordinaryExposureCurve.Evaluate(time));
}

private void UpdateRainyColorGrading(float time)
{
    if (_whiteBalanceRainy == null || _colorAdjustmentsRainy == null) return;

    // Температура (уходим в холод)
    _whiteBalanceRainy.temperature.Override(rainyTempCurve.Evaluate(time));
    
    // Тинт +5: добавляет легкий "болотный" или холодный оттенок, характерный для дождя
    _whiteBalanceRainy.tint.Override(5f);

    // Насыщенность (приглушаем мир)
    _colorAdjustmentsRainy.saturation.Override(rainySatCurve.Evaluate(time));

    // Контраст
    _colorAdjustmentsRainy.contrast.Override(rainyContrastCurve.Evaluate(time));
}


private void UpdateStormColorGrading(float time)
{
    if (_whiteBalanceStorm == null || _colorAdjustmentsStorm == null) return;

    // Температура (ледяной спектр)
    _whiteBalanceStorm.temperature.Override(stormTempCurve.Evaluate(time));
    
    // Тинт +10: эффект "перед грозой", небо становится тяжелым и зеленоватым
    _whiteBalanceStorm.tint.Override(10f);

    // Насыщенность (мир теряет краски)
    _colorAdjustmentsStorm.saturation.Override(stormSatCurve.Evaluate(time));

    // Контраст (драматичные тени)
    _colorAdjustmentsStorm.contrast.Override(stormContrastCurve.Evaluate(time));
}
    private float GetNoonWeight(float time)
    {
        float weight = Mathf.Clamp01(1f - Mathf.Abs(time - 12.5f) / 4.5f);
        return Mathf.SmoothStep(0, 1, weight);
    }

}