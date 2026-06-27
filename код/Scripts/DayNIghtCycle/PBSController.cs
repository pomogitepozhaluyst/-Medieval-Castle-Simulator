using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class PBSController : MonoBehaviour
{
    public VolumeProfile profileClear;
    public VolumeProfile profileCloudy;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;
    public DayNightController dayNight; 

    private PhysicallyBasedSky _pbsSkyClear;
    private PhysicallyBasedSky _pbsSkyCloudy;
    private PhysicallyBasedSky _pbsSkyRainy;
    private PhysicallyBasedSky _pbsSkyStormy;
    private float _skyRotationAccumulator;

    private void OnEnable() => CacheComponents();

    private void Start()
    {
        CacheComponents();
        UpdateAllSystems();
    }

    private void OnValidate()
    {
        CacheComponents();
        UpdateAllSystems();
    }

    private void Update()
    {
        UpdateAllSystems();
    }

    private void CacheComponents()
    {
        // Кэшируем только если ссылки пусты (один раз при запуске или изменении профайла)
        if (profileClear != null && _pbsSkyClear == null) {profileClear.TryGet(out _pbsSkyClear);}
        if (profileCloudy != null && _pbsSkyCloudy == null) profileCloudy.TryGet(out _pbsSkyCloudy);
        if (profileRainy != null && _pbsSkyRainy == null) profileRainy.TryGet(out _pbsSkyRainy);
        if (profileStormy != null && _pbsSkyStormy == null) profileStormy.TryGet(out _pbsSkyStormy);
    }

    public void UpdateAllSystems()
    {
        if (dayNight == null) return;
        CacheComponents();
        // Берем чистое время напрямую
        float time = dayNight.timeOfDay;
        
        // t для интерполяции (0 в полночь, 1 в полдень)
        //float t = 1.0f - Mathf.Abs(time - 12f) / 12f;

        //UpdateAtmosphereClear(t);
        //UpdateAtmosphereCloudy(t);
        //UpdateAtmosphereRainy(t);
        //UpdateAtmosphereStorm(t);
        //UpdateStarsClear(t, time);
        //UpdateStarsCloudy(t, time);
        //UpdateStarsRainy(t, time);
        //UpdateStarsStormy(t, time);
    }

private void UpdateAtmosphereClear(float t)
{
    _pbsSkyClear.exposure.value = 0.0f;

    // 1. RAYLEIGH (Глубина неба)
    // Увеличиваем синий канал до 0.3, чтобы зенит был сочнее и не выбелялся.
    _pbsSkyClear.airDensityR.value = 0.065f;
    _pbsSkyClear.airDensityG.value = 0.110f;
    _pbsSkyClear.airDensityB.value = 0.300f; // Был 0.24, стал 0.3

    // 2. GROUND TINT
    _pbsSkyClear.groundTint.value = new Color(121, 121, 121) * t;

    // 3. AEROSOL (Золотистая дымка рассвета)
    // Увеличиваем плотность, чтобы лучи солнца "застревали" в воздухе
    _pbsSkyClear.aerosolDensity.value = 0.025f; // Был 0.012
    _pbsSkyClear.aerosolAnisotropy.value = 0.94f; 
    
    // Поднимаем аэрозоль выше, чтобы он окутывал башни
    _pbsSkyClear.aerosolMaximumAltitude.value = 2500.0f; 
    
    // Делаем тинт чуть более насыщенным золотистым: rgb(121, 121, 121)
    _pbsSkyClear.aerosolTint.value = new Color(0.96f, 0.90f, 0.82f);

    // 4. ГЕОМЕТРИЯ
    // Сдвиг 0.4 сделает градиент неба более плавным и "киношным"
    _pbsSkyClear.horizonZenithShift.value = 0.4f; 
}


private void UpdateAtmosphereCloudy(float t)
{
    _pbsSkyCloudy.exposure.value = 0.0f;

    // 1. RAYLEIGH (Мягкое дневное небо)
    // Удерживаем баланс: небо голубое, но "разбавленное" белым светом.
    _pbsSkyCloudy.airDensityR.value = 0.085f; 
    _pbsSkyCloudy.airDensityG.value = 0.125f; 
    _pbsSkyCloudy.airDensityB.value = 0.260f; 

    // 2. GROUND TINT (Твоя теплая база)
    _pbsSkyCloudy.groundTint.value = new Color(0.18f, 0.14f, 0.1f) * t;

    // 3. AEROSOL (Воздух и объем)
    // Увеличиваем плотность до 0.03. Это создаст ту самую дымку, 
    // которая сделает дальние стены замка чуть мягче ближних.
    _pbsSkyCloudy.aerosolDensity.value = 0.03f; 
    
    // 0.88 — солнце будет выглядеть как яркий, слегка размытый шар.
    _pbsSkyCloudy.aerosolAnisotropy.value = 0.88f; 
    
    // Поднимаем аэрозоль до 1500м, чтобы он равномерно заполнял пространство.
    _pbsSkyCloudy.aerosolMaximumAltitude.value = 1500.0f; 
    
    // Тинт аэрозоля — теплый молочный (Hex: #F2EBE1)
    _pbsSkyCloudy.aerosolTint.value = new Color(0.95f, 0.92f, 0.88f);

    // 4. ГЕОМЕТРИЯ
    // 0.65f — чуть приподнимаем горизонт, чтобы небо казалось более "заполненным" облаками.
    _pbsSkyCloudy.horizonZenithShift.value = 0.65f; 
}

private void UpdateAtmosphereRainy(float t)
{
    _pbsSkyRainy.exposure.value = 0.0f;

    // 1. RAYLEIGH (Холодная основа)
    _pbsSkyRainy.airDensityR.value = 0.140f; 
    _pbsSkyRainy.airDensityG.value = 0.170f; 
    _pbsSkyRainy.airDensityB.value = 0.280f; 

    // 2. GROUND TINT (Холодная земля: #1A1C21)
    _pbsSkyRainy.groundTint.value = new Color(0.1f, 0.11f, 0.13f) * t;

    // 3. AEROSOL (Влажная пелена)
    _pbsSkyRainy.aerosolDensity.value = 0.065f; // Чуть-чуть плотнее
    
    // 0.75 — еще больше рассеиваем свет, чтобы солнце окончательно "погасло"
    _pbsSkyRainy.aerosolAnisotropy.value = 0.75f; 
    
    _pbsSkyRainy.aerosolMaximumAltitude.value = 1800.0f; 
    
    // Тинт: делаем его чуть более серым и менее насыщенным синим (#767E8C)
    _pbsSkyRainy.aerosolTint.value = new Color(0.46f, 0.49f, 0.55f);

    // 4. ГЕОМЕТРИЯ
    _pbsSkyRainy.horizonZenithShift.value = 0.85f; // Максимально "низкое" небо
}



private void UpdateAtmosphereStorm(float t)
{
    _pbsSkyStormy.exposure.value = 0.0f;

    // 1. RAYLEIGH (Нейтральный стальной базис)
    _pbsSkyStormy.airDensityR.value = 0.215f; 
    _pbsSkyStormy.airDensityG.value = 0.218f;
    _pbsSkyStormy.airDensityB.value = 0.225f;

    // 2. AEROSOL (Плотность и характер рассеивания)
    _pbsSkyStormy.aerosolDensity.value = 0.08f; 
    
    // ВОТ ОНА, ТЕПЕРЬ ТОЧНО ТУТ:
    _pbsSkyStormy.aerosolAnisotropy.value = 0.75f; 
    
    _pbsSkyStormy.aerosolMaximumAltitude.value = 1500.0f; 
    _pbsSkyStormy.aerosolTint.value = new Color(0.38f, 0.42f, 0.48f);

    // 3. GROUND TINT (Отражение земли)
    _pbsSkyStormy.groundTint.value = new Color(0.1f, 0.11f, 0.13f) * t;

    // 4. ГЕОМЕТРИЯ (Давящий горизонт)
    _pbsSkyStormy.horizonZenithShift.value = 0.9f; 
}



    private void UpdateStarsClear(float t, float timeOfDay)
    {
        // Звезды гаснут по мере приближения к полдню
        float starIntensity = Mathf.Lerp(4.5f, 0f, Mathf.Pow(t, 4)); 
        _pbsSkyClear.spaceEmissionMultiplier.value = starIntensity;

        if (Application.isPlaying)
        {
            _skyRotationAccumulator += Time.deltaTime * 0.02f;
        }
        else
        {
            // В редакторе звезды просто зависят от часа
            _skyRotationAccumulator = timeOfDay * 15f; 
        }

        // Чешская широта 50 градусов
        _pbsSkyClear.spaceRotation.value = new Vector3(50f, _skyRotationAccumulator, 15f);
    }

        private void UpdateStarsCloudy(float t, float timeOfDay)
    {
        // Звезды гаснут по мере приближения к полдню
        float starIntensity = Mathf.Lerp(4.5f, 0f, Mathf.Pow(t, 4)); 
        _pbsSkyCloudy.spaceEmissionMultiplier.value = starIntensity;

        if (Application.isPlaying)
        {
            _skyRotationAccumulator += Time.deltaTime * 0.02f;
        }
        else
        {
            // В редакторе звезды просто зависят от часа
            _skyRotationAccumulator = timeOfDay * 15f; 
        }

        // Чешская широта 50 градусов
        _pbsSkyCloudy.spaceRotation.value = new Vector3(50f, _skyRotationAccumulator, 15f);
    }


        private void UpdateStarsRainy(float t, float timeOfDay)
    {
        // Звезды гаснут по мере приближения к полдню
        float starIntensity = Mathf.Lerp(4.5f, 0f, Mathf.Pow(t, 4)); 
        _pbsSkyRainy.spaceEmissionMultiplier.value = starIntensity;

        if (Application.isPlaying)
        {
            _skyRotationAccumulator += Time.deltaTime * 0.02f;
        }
        else
        {
            // В редакторе звезды просто зависят от часа
            _skyRotationAccumulator = timeOfDay * 15f; 
        }

        // Чешская широта 50 градусов
        _pbsSkyRainy.spaceRotation.value = new Vector3(50f, _skyRotationAccumulator, 15f);
    }

        private void UpdateStarsStormy(float t, float timeOfDay)
    {
        // Звезды гаснут по мере приближения к полдню
        float starIntensity = Mathf.Lerp(4.5f, 0f, Mathf.Pow(t, 4)); 
        _pbsSkyStormy.spaceEmissionMultiplier.value = starIntensity;

        if (Application.isPlaying)
        {
            _skyRotationAccumulator += Time.deltaTime * 0.02f;
        }
        else
        {
            // В редакторе звезды просто зависят от часа
            _skyRotationAccumulator = timeOfDay * 15f; 
        }

        // Чешская широта 50 градусов
        _pbsSkyStormy.spaceRotation.value = new Vector3(50f, _skyRotationAccumulator, 15f);
    }
}