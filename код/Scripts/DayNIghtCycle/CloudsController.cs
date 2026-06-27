using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class CloudsController : MonoBehaviour
{
    public DayNightController dayNight;
    public WeatherState currentState = WeatherState.Clear;
    public VolumeProfile profileClear;
    public VolumeProfile profileCloudy;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;


    [Header("KCD 2 Cloud Colors")]
    private VolumetricClouds _clearClouds;
    private VolumetricClouds _cloudyClouds;
    private VolumetricClouds _rainyClouds;
    private VolumetricClouds _stormyClouds;
    public float windSpeed = 5.0f;
    [Range(0, 360)] public float windDirection = 45f;
    private void OnEnable() => CacheComponents();
    private void OnValidate() => CacheComponents();

    private void CacheComponents()
    {
        // Кэшируем только если ссылки пусты (один раз при запуске или изменении профайла)
        if (profileClear != null) {profileClear.TryGet(out _clearClouds); }
        if (profileCloudy != null) profileCloudy.TryGet(out _cloudyClouds);
        if (profileRainy != null) profileRainy.TryGet(out _rainyClouds);
        if (profileStormy != null) profileStormy.TryGet(out _stormyClouds);
    }

    public void Update()
    {
        if (dayNight == null) { CacheComponents(); return; }

        float time = dayNight.timeOfDay;
//        UpdateClearClouds(time);
        UpdateCloudyClouds(time);
 //       UpdateOvercastClouds(time);
  //      UpdateStormyClouds(time);
    }

void UpdateClearClouds(float time)
{
    if (_clearClouds == null) return;
    
    _clearClouds.cloudPreset = VolumetricClouds.CloudPresets.Custom;

    // 1. ФОРМА (Малооблачно: редкие, рваные фрагменты)
    // Ставим плотность на минимум, чтобы они едва угадывались
    _clearClouds.densityMultiplier.Override(0.12f); 
    // ShapeFactor 0.5 разбросает их далеко друг от друга
    _clearClouds.shapeFactor.Override(0.5f);      
    // Максимальная эрозия "съест" лишнюю массу, оставляя только легкие перья
    _clearClouds.erosionFactor.Override(0.9f);    

    // 2. ГЕОМЕТРИЯ (Очень высоко)
    // В ясный день облака обычно выше. Это освободит горизонт для замка.
    _clearClouds.bottomAltitude.Override(5000f);  
    _clearClouds.altitudeRange.Override(500f);    // Слой совсем тонкий

    // 3. ОСВЕЩЕНИЕ (Прозрачность воздуха)
    _clearClouds.multiScattering.Override(0.95f); // Почти полная прозрачность
    _clearClouds.powderEffectIntensity.Override(0.9f); // Яркий блик на тонких краях
    
    // Убираем затемнение совсем, чтобы они были белыми
    _clearClouds.ambientLightProbeDimmer.Override(0.05f); 

    // 4. ТЕНИ (Почти отсутствуют)
    _clearClouds.shadows.Override(true);
    _clearClouds.shadowOpacity.Override(0.15f);   // Едва заметные пятна на земле
    _clearClouds.shadowResolution.Override(VolumetricClouds.CloudShadowResolution.Medium256); 

    // 5. ЦВЕТ (Чистый воздух)
    _clearClouds.scatteringTint.Override(Color.white);

    // 6. ВЕТЕР
    WindParameter.WindParamaterValue speedVal = new WindParameter.WindParamaterValue { customValue = windSpeed };
    WindParameter.WindParamaterValue dirVal = new WindParameter.WindParamaterValue { customValue = windDirection };
    _clearClouds.globalWindSpeed.Override(speedVal);
    _clearClouds.orientation.Override(dirVal);
}
void UpdateCloudyClouds(float time)
{
    if (_cloudyClouds == null) return;

    _cloudyClouds.cloudPreset = VolumetricClouds.CloudPresets.Custom;

    // 1. ФОРМА (Делаем "островки" облаков более выраженными)
    _cloudyClouds.densityMultiplier.Override(0.32f); // Чуть-чуть снизим плотность для "светимости"
    _cloudyClouds.shapeFactor.Override(0.9f);      // Увеличиваем разрыв между облаками
    _cloudyClouds.erosionFactor.Override(0.25f);    // Края еще четче

    // 2. ГЕОМЕТРИЯ
    _cloudyClouds.bottomAltitude.Override(3400f);   // Поднимем еще на 200м для простора
    _cloudyClouds.altitudeRange.Override(1800f);    // Сделаем чуть тоньше, чтобы солнце их "пробивало"

    // 3. ОСВЕЩЕНИЕ (Больше "внутреннего" света)
    _cloudyClouds.multiScattering.Override(0.75f);  // Свет лучше рассеивается внутри
    _cloudyClouds.powderEffectIntensity.Override(0.85f); // Края на рассвете будут гореть ярче
    
    _cloudyClouds.ambientLightProbeDimmer.Override(0.3f); // Низ станет чуть светлее

    // 4. ТЕНИ (Мягкая динамика)
    _cloudyClouds.shadows.Override(true);
    _cloudyClouds.shadowOpacity.Override(0.6f);     // Делаем тени менее "черными"
    _cloudyClouds.shadowResolution.Override(VolumetricClouds.CloudShadowResolution.Medium256);

    // 5. ЦВЕТ (Чистота рассвета)
    float morningFactor = Mathf.Clamp01(1f - Mathf.Abs(time - 7f) / 2f);
    _cloudyClouds.scatteringTint.Override(Color.Lerp(Color.white, new Color(1f, 0.98f, 0.92f), morningFactor));

    // 6. ВЕТЕР
    WindParameter.WindParamaterValue speedVal = new WindParameter.WindParamaterValue { customValue = windSpeed * 1.2f };
    WindParameter.WindParamaterValue dirVal = new WindParameter.WindParamaterValue { customValue = windDirection };
    _cloudyClouds.globalWindSpeed.Override(speedVal);
    _cloudyClouds.orientation.Override(dirVal);
}
void UpdateOvercastClouds(float time)
{
    if (_rainyClouds == null) return; 

    _rainyClouds.cloudPreset = VolumetricClouds.CloudPresets.Custom;

    // 1. СТРУКТУРА (Сплошной купол)
    // Высокая плотность (0.8), чтобы полностью закрыть синеву неба.
    _rainyClouds.densityMultiplier.Override(0.8f); 
    // Низкий ShapeFactor (0.35) делает облака "размазанными" по всему горизонту.
    _rainyClouds.shapeFactor.Override(0.35f);      
    // Высокая эрозия (0.7) убирает четкие границы кучевых облаков.
    _rainyClouds.erosionFactor.Override(0.7f);    

    // 2. ГЕОМЕТРИЯ (Низкое небо Богемии)
    // Опускаем до 800м. Это создает ощущение, что тучи вот-вот зацепят башни.
    _rainyClouds.bottomAltitude.Override(800f); 
    _rainyClouds.altitudeRange.Override(1500f);  

    // 3. ОСВЕЩЕНИЕ (Тяжесть и отсутствие бликов)
    // Снижаем рассеивание (0.2), чтобы убрать солнечный "блеск".
    _rainyClouds.multiScattering.Override(0.2f); 
    _rainyClouds.powderEffectIntensity.Override(0.1f); 
    
    // Dimmer на 0.85 — делает низ облаков темным и реалистично тяжелым.
    _rainyClouds.ambientLightProbeDimmer.Override(0.85f); 

    // 4. ТЕНИ (Диффузный свет)
    _rainyClouds.shadows.Override(true);
    // Почти полная блокировка прямого света (0.9), оставляем только мягкий Ambient.
    _rainyClouds.shadowOpacity.Override(0.9f);    
    _rainyClouds.shadowResolution.Override(VolumetricClouds.CloudShadowResolution.Medium256);

    // 5. ЦВЕТ (Стальной градиент)
    // Нейтральный серо-голубой цвет #8C94A6
    _rainyClouds.scatteringTint.Override(new Color(0.45f, 0.47f, 0.5f));

    // 6. ВЕТЕР
    WindParameter.WindParamaterValue speedVal = new WindParameter.WindParamaterValue { customValue = windSpeed * 1.1f };
    WindParameter.WindParamaterValue dirVal = new WindParameter.WindParamaterValue { customValue = windDirection };
    _rainyClouds.globalWindSpeed.Override(speedVal);
    _rainyClouds.orientation.Override(dirVal);
}

void UpdateStormyClouds(float time)
{
    if (_stormyClouds == null) return;

    _stormyClouds.cloudPreset = VolumetricClouds.CloudPresets.Custom;

    // 1. ФОРМА (без изменений)
    _stormyClouds.densityMultiplier.Override(0.85f); 
    _stormyClouds.shapeFactor.Override(0.6f);      
    _stormyClouds.erosionFactor.Override(0.95f);    

    // 2. ГЕОМЕТРИЯ (без изменений)
    _stormyClouds.bottomAltitude.Override(700f);    
    _stormyClouds.altitudeRange.Override(3500f);   

    // 3. ОСВЕЩЕНИЕ (Убираем розовый засвет)
    // В 7 утра (morningWeight) мы снижаем многократное рассеивание, 
    // чтобы розовый свет солнца не "застревал" внутри туч.
    float morningWeight = Mathf.Clamp01(1f - Mathf.Abs(time - 7.0f) / 2.0f);
    _stormyClouds.multiScattering.Override(Mathf.Lerp(0.25f, 0.05f, morningWeight));
    
    _stormyClouds.powderEffectIntensity.Override(Mathf.Lerp(0.4f, 0.1f, morningWeight));
    _stormyClouds.ambientLightProbeDimmer.Override(0.8f); 

    // 4. ТЕНИ
    _stormyClouds.shadows.Override(true);
    _stormyClouds.shadowOpacity.Override(0.95f);    

    // 5. ЦВЕТ (Борьба с розовым рассветом)
    // В 15:00 нам нужен (0.35, 0.38, 0.45)
    // В 07:00 нам нужен холодный, почти сине-зеленый тон, чтобы погасить розовый
    Color dayTint = new Color(0.35f, 0.38f, 0.45f);
    Color morningAntiPinkTint = new Color(0.2f, 0.35f, 0.35f); // "Холодный свинец"
    
    _stormyClouds.scatteringTint.Override(Color.Lerp(dayTint, morningAntiPinkTint, morningWeight));

    // 6. ВЕТЕР
    WindParameter.WindParamaterValue speedVal = new WindParameter.WindParamaterValue { customValue = windSpeed * 5.0f };
    WindParameter.WindParamaterValue dirVal = new WindParameter.WindParamaterValue { customValue = windDirection };
    _stormyClouds.globalWindSpeed.Override(speedVal);
    _stormyClouds.orientation.Override(dirVal);
}
}