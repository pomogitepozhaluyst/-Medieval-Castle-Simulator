using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class DayNightController : MonoBehaviour
{
    [Header("Time Settings")]
    [Range(0f, 24f)] public float timeOfDay = 12.0f;
    public int daysPassed = 0;
    public float timeSpeed = 0.05f;

    [Header("Sun Settings")]
    public Light sunLight;

    [Header("Moon Settings")]
    public Light moonLight;
    [Header("Sky Settings")]
    AnimationCurve intensityCurve;

    AnimationCurve temperatureCurve;
    AnimationCurve moonIntensityCurve;
    AnimationCurve moonTemperatureCurve;
    AnimationCurve shadowDimmerCurve;
    AnimationCurve shadowBiasCurve;
    AnimationCurve shadowNearPlaneCurve;
    AnimationCurve angularDiameterCurve;
    AnimationCurve shadowNormalBiasCurve;
    AnimationCurve flareSizeCurve;
    AnimationCurve flareFallowCurve;
 AnimationCurve moonStrengthCurve;
  Gradient tint;
 
     AnimationCurve moonBiasCurve;
    private void Update() => UpdateTime();

    void Init()
    {
intensityCurve = new AnimationCurve(
    new Keyframe(0f, 0f),

    new Keyframe(3f, 0f),
    //new Keyframe(5f, 2000f),
    new Keyframe(6f, 5000f),    // sunrise (таблица)

    //ew Keyframe(8f, 20000f),   // cloudy level
    new Keyframe(12f, 110000f), // noon

    //new Keyframe(16f, 90000f),
    new Keyframe(18f, 5000f),
    //new Keyframe(20f, 20000f),

   // new Keyframe(21f, 5000f),   // sunset
    //new Keyframe(21.5f, 0f),

    new Keyframe(24f, 0f)
);
temperatureCurve = new AnimationCurve(
    new Keyframe(0f, 2200f),

    new Keyframe(4.0f, 2500f),
    new Keyframe(4.5f, 5000f),

    //  new Keyframe(5f, 5000f),

    new Keyframe(8f, 5500f),
    new Keyframe(12f, 6500f),

    new Keyframe(18f, 5000f),
    new Keyframe(19.5f, 4500f),
    new Keyframe(20.5f, 4500f),
    new Keyframe(21.5f, 4500f),

    new Keyframe(24f, 2200f)
);
            moonIntensityCurve = new AnimationCurve(
                new Keyframe(0f, 0.25f),      
                new Keyframe(3f, 0.35f),       
                new Keyframe(5f, 0.15f),    
                new Keyframe(6f, 0f),        
                new Keyframe(20f, 0.15f),   
                new Keyframe(22f, 0.35f),     
                new Keyframe(24f, 0.25f)
            );


            moonTemperatureCurve = new AnimationCurve(
                new Keyframe(0f, 8000f),     // Полночь (Арктический синий)
                new Keyframe(3f, 8500f),     // Перед рассветом (Самый холодный момент, "Синий час")
                new Keyframe(5f, 9000f),     // Утро (Луна уходит, свет теплеет до нейтрального)
                new Keyframe(6f, 9000f),     // Полдень (Если луна видна днем, она нейтрально-белая)
                new Keyframe(18f, 9000f),     // Вечер (Начинает холодать)
                new Keyframe(21f, 8500f),    // Сумерки (Возврат к синему спектру)
                new Keyframe(24f, 8000f)
            );


            shadowDimmerCurve = new AnimationCurve(
                new Keyframe(5f, 0.9f), 
                new Keyframe(12f, 0.9f), 
                new Keyframe(20f, 1f)
            );

            angularDiameterCurve = new AnimationCurve(
                new Keyframe(7f, 3.1f),      // Утро: легкое размытие из-за дымки
                new Keyframe(12f, 0.5f),    // Полдень: бритвенная резкость (стиль KCD)
                new Keyframe(20, 1f)     // Закат: сильное размытие краев (Penumbra)
                //new Keyframe(21f, 4.0f)
            );
            flareSizeCurve = new AnimationCurve(
                new Keyframe(4f, 0.4f),      // Утро: легкое размытие из-за дымки
                new Keyframe(12f, 1.44f),    // Полдень: бритвенная резкость (стиль KCD)
                new Keyframe(20, 1.5f)     // Закат: сильное размытие краев (Penumbra)
                //new Keyframe(21f, 4.0f)
            );

            flareFallowCurve = new AnimationCurve(
                new Keyframe(5f, 4f),      // Утро: легкое размытие из-за дымки
                new Keyframe(12f, 4f),    // Полдень: бритвенная резкость (стиль KCD)
                new Keyframe(20, 5.6f)     // Закат: сильное размытие краев (Penumbra)
                //new Keyframe(21f, 4.0f)
            );


            tint = new Gradient();
            tint.SetKeys(
                new GradientColorKey[] { 
                    new(new Color32(10, 12, 20, 255), 0.0f),  // Ночь #0A0C14
                    new(new Color32(26, 24, 43, 255), 0.25f), // Утро #1A182B
                    new(new Color32(58, 68, 89, 255), 0.5f),  // Полдень #3A4459
                    new(new Color32(31, 35, 46, 255), 0.75f), // Вечер #1F232E
                    new(new Color32(10, 12, 20, 255), 1.0f)   // Ночь
                },
                new GradientAlphaKey[] { new(1.0f, 0.0f), new(1.0f, 1.0f) }
            );

            moonStrengthCurve = new AnimationCurve(
                new Keyframe(0f, 1f),       // Полночь - полная сила
                new Keyframe(5f, 0.5f),     // Предрассветное затухание
                new Keyframe(7f, 0f),       // Утро - луна выключена
                new Keyframe(18f, 0f),      // День - выключена
                new Keyframe(20f, 0.6f),    // Вечер - начинает светить
                new Keyframe(24f, 1f)       // Полночь
            );



            UpdateLighting();
            FindAnyObjectByType<ExposureController>()?.Update();
           // FindObjectOfType<PBSController>()?.UpdateAllSystems();
          //  FindObjectOfType<IndirectLightingManager>()?.Update();
          //  FindObjectOfType<ColorGradingController>()?.UpdateAll();
            FindAnyObjectByType<FogController>()?.RefreshAllSystems();
         //   FindObjectOfType<VignetteController>()?.Update();
        //    FindObjectOfType<GrainController>()?.Update();
         //   FindObjectOfType<BloomController>()?.Update();
         //   FindObjectOfType<CinematicColorController>()?.Update();
        //    FindObjectOfType<LensController>()?.ApplyAllOptics();
        //    FindObjectOfType<ContactShadowsController>()?.Update();
        //    FindObjectOfType<ReflectionsController>()?.Update();
        //    FindObjectOfType<CloudsController>()?.Update();
          //  FindObjectOfType<MicroShadowsController>()?.Update();
    }
    public void OnValidate()  
    {
        if (!Application.isPlaying){
            Init();
        }
    }
    void Start()
    {
        Init();
    }

    private void UpdateTime()
    {
        if (Application.isPlaying)
        {
        timeOfDay += Time.deltaTime * timeSpeed;

        // Если время перевалило за полночь — увеличиваем счетчик дней
        if (timeOfDay >= 24f)
        {
            timeOfDay = 0f;
            daysPassed++;
        }
            UpdateLighting();
        }
    }

    public void SetTime(float hour) => timeOfDay = hour;



    public void UpdateLighting()
    {
        UpdateSunAngle();
        UpdateSunIntensity();

        bool isDay = timeOfDay > 4.0f && timeOfDay < 21f;
        if (isDay)
        {
            moonLight.shadows = LightShadows.None;
            
            sunLight.shadows = LightShadows.Soft;
            
            UpdateSunShadows();
        }
        else
        {
            sunLight.shadows = LightShadows.None;
            moonLight.shadows = LightShadows.Soft;
            
            //UpdateMoonShadows();
        }
        UpdateMoonRotation();
        UpdateMoonIntensity();
        //UpdateMoonAmbient();
    }

private void UpdateSunAngle()
{
    if (sunLight == null) return;

    float latitude = 50f;          // широта
    float declination = 19f;       // конец весны / начало лета
    float solarNoon = 13f;         // солнечный полдень

    float phi = latitude * Mathf.Deg2Rad;
    float delta = declination * Mathf.Deg2Rad;

    // часовой угол
    float hourAngle = (timeOfDay - solarNoon) * 15f;
    float h = hourAngle * Mathf.Deg2Rad;

    // высота солнца
    float sinAltitude =
        Mathf.Sin(phi) * Mathf.Sin(delta) +
        Mathf.Cos(phi) * Mathf.Cos(delta) * Mathf.Cos(h);

    float altitude = Mathf.Asin(Mathf.Clamp(sinAltitude, -1f, 1f)) * Mathf.Rad2Deg;

    // азимут
    float y = Mathf.Sin(h);
    float x = Mathf.Cos(h) * Mathf.Sin(phi) - Mathf.Tan(delta) * Mathf.Cos(phi);

    float azimuth = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

    // поворот Directional Light
    sunLight.transform.rotation =
        Quaternion.Euler(altitude, 180f - azimuth, 0f);
}

private void UpdateMoonRotation()
{
    if (moonLight == null) return;

    float latitude = 50f;
    float solarNoon = 12.83f;

    // чтобы луна появлялась около 20:00
    float moonRiseOffset = 0f;

    // часовой угол
    float moonHrAngle = (timeOfDay - solarNoon) * 15f - 180f + moonRiseOffset;

    // небольшой наклон орбиты (чтобы не было идеально ровно)
    float moonDeclination = 5f;

    float phi = latitude * Mathf.Deg2Rad;
    float delta = moonDeclination * Mathf.Deg2Rad;
    float h = moonHrAngle * Mathf.Deg2Rad;

    float sinAlt = Mathf.Sin(phi) * Mathf.Sin(delta) + Mathf.Cos(phi) * Mathf.Cos(delta) * Mathf.Cos(h);
    float altitude = Mathf.Asin(Mathf.Clamp(sinAlt, -1f, 1f)) * Mathf.Rad2Deg;

    float y = Mathf.Sin(h);
    float x = Mathf.Cos(h) * Mathf.Sin(phi) - Mathf.Tan(delta) * Mathf.Cos(phi);
    float azimuth = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

    moonLight.transform.localRotation = Quaternion.Euler(altitude, 180f - azimuth, 0f);
}
public void UpdateSunIntensity()
{
    if (sunLight == null) return;

    sunLight.intensity = intensityCurve.Evaluate(timeOfDay);
}

private void UpdateMoonIntensity()
{
    if (moonLight == null || sunLight == null) return;

    // 1. Получаем высоты светил
 /*   float sAlt = sunLight.transform.localRotation.eulerAngles.x;
    if (sAlt > 180) sAlt -= 360;

    float mAlt = moonLight.transform.localRotation.eulerAngles.x;
    if (mAlt > 180) mAlt -= 360;

    // 2. РАСЧЕТ ФАЗЫ (Moon Phase)
    // Оставляем твою логику: 1.0 в полнолуние, 0.0 в новолуние
    float moonCycle = 29.53f;
    float phaseBase = 0.5f * (1f + Mathf.Cos(((daysPassed % moonCycle) / moonCycle) * Mathf.PI * 2f));
    
    // Возводим в степень 8, чтобы "серп" был тусклым, а "полная луна" — яркой
    float phaseMultiplier = Mathf.Pow(phaseBase, 8.0f); 

    // 3. АТМОСФЕРНОЕ ЗАТУХАНИЕ (Extinction)
    // Луна тоже теряет яркость у горизонта
    float mSinAlt = Mathf.Max(Mathf.Sin(Mathf.Max(mAlt, 0f) * Mathf.Deg2Rad), 0.01f);
    float airMass = 1.0f / mSinAlt;
    float extinction = Mathf.Pow(0.85f, airMass); // 0.85 — прозрачность ночного воздуха

    // 4. ПОДАВЛЕНИЕ РАССВЕТОМ (Dawn Suppression)
    // Когда солнце выше -6 градусов, лунный свет физически "растворяется" в небе
    float dawnSuppression = Mathf.Clamp01(-sAlt / 6f);

    // 5. ФИНАЛЬНЫЙ РЕЗУЛЬТАТ (Lux)
    // В полнолуние в зените даем ~0.8 Lux. Это чуть выше реальности (0.25), 
    // но для геймплея KCD — в самый раз.
    moonLight.intensity = 0.8f * phaseMultiplier * extinction * dawnSuppression;*/

   // moonLight.intensity = moonIntensityCurve.Evaluate(timeOfDay);
}








// Рекомендуемые настройки для HDRP Light Node
public void UpdateSunShadows()
{
    if (sunLight == null) return;

    var hdData = sunLight.GetComponent<HDAdditionalLightData>();
    if (hdData == null) return;

//    float nearPlane = shadowNearPlaneCurve.Evaluate(timeOfDay);

    // 1. Плотность теней (Dimmer)
    // В стиле KCD тени в полдень не должны быть черными (воздушная перспектива)
    //hdData.shadowDimmer = shadowDimmerCurve.Evaluate(timeOfDay); 
    
    // 2. Умный Bias
    // Чем ниже солнце к горизонту, тем выше должен быть Normal Bias
    // чтобы избежать "акне" на вертикальных стенах башен.
    //sunLight.shadowBias = shadowBiasCurve.Evaluate(timeOfDay);
    
    // Плавное увеличение normal bias к вечеру/утру
    //float normalBiasMultiplier = Mathf.Lerp(1.5f, 5.0f, Mathf.Abs(Mathf.Sin(timeOfDay * Mathf.PI / 12f)));
    //sunLight.shadowNormalBias = shadowNormalBiasCurve.Evaluate(timeOfDay);

    // 3. Near Plane
    // Осторожно: слишком маленькое значение (0.1) на больших дистанциях 
    // может вызвать потерю точности (Z-fighting) в тенях.
    //sunLight.shadowNearPlane = nearPlane;

    // 4. Мягкость (Angular Diameter)
    // Это физический размер диска солнца. 0.5 - реальное солнце. 
    // Значения выше 2.0 делают тени очень размытыми.
    /*hdData.angularDiameter = angularDiameterCurve.Evaluate(timeOfDay);
    hdData.flareSize =flareSizeCurve.Evaluate(timeOfDay);
    hdData.flareFalloff = flareFallowCurve.Evaluate(timeOfDay);*/
    //hdData.shadowTint = tint.Evaluate(timeOfDay / 24f);

    // 5. Важный фикс для HDRP: Fade Distance
    // Чтобы тени не исчезали внезапно, можно тоже привязать к кривой
    // hdData.shadowFadeDistance = 150f; 
}
public void UpdateMoonShadows() 
    {
        if (moonLight == null) return;

        // 1. Получаем значения из кривых по твоему времени
        float strength = moonStrengthCurve.Evaluate(timeOfDay);
        float bias = moonBiasCurve.Evaluate(timeOfDay);

        // 2. Применяем параметры к источнику света
        moonLight.shadowStrength = strength;
        moonLight.shadowBias = bias;
        moonLight.shadowNormalBias = bias * 3f;
        
    }

}