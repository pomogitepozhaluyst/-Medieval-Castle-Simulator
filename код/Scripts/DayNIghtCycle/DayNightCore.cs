/*using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class DayNightCore
{
    private const float SUNRISE_START = 4.4f;
    private const float SUNRISE_END = 8.5f;
    private const float SUNSET_START = 19f;
    private const float SUNSET_END = 21.5f;
    
    private readonly Light _sunLight;
    private readonly Light _moonLight;
    private readonly VolumeProfile _volumeProfile;
    
    // Переменные для сглаживания
    private float _currentSunIntensity;
    private float _currentSunTemperature;

    public DayNightCore(Light sunLight, Light moonLight, VolumeProfile volumeProfile)
    {
        _sunLight = sunLight;
        _moonLight = moonLight;
        _volumeProfile = volumeProfile;
        if (_volumeProfile != null) _volumeProfile.TryGet(out _sky);
        
        // Инициализация сглаживающих переменных
        _currentSunIntensity = 0f;
        _currentSunTemperature = 6500f;
    }

    public void UpdateAllLighting(float timeOfDay, float timeSpeed)
    {
        UpdateStarRotation(timeSpeed);
        UpdateSunAngle(timeOfDay);
        UpdateSunIntensity();
        UpdateSunTemperature();
        UpdateSunColorFilter();
        UpdateMoonRotation(timeOfDay);
        //UpdateMoon(controller, timeOfDay);
        UpdateSky(controller, timeOfDay);
    }

    private void UpdateStarRotation(float timeSpeed)
    {
        _starRotation += Time.deltaTime * timeSpeed * 0.1f;
        if (_starRotation > 360f) _starRotation -= 360f;
    }

private void UpdateSunAngle(float time)
    {
        // 1. Параметры Богемии
        float latitude = 50f; 
        float declination = 20f; // Конец мая
        float solarNoon = 12.83f; 

        float hrAngle = (time - solarNoon) * 15f; 
        float phi = latitude * Mathf.Deg2Rad;
        float delta = declination * Mathf.Deg2Rad;
        float h = hrAngle * Mathf.Deg2Rad;

        // 2. Высота (Altitude)
        float sinAlt = Mathf.Sin(phi) * Mathf.Sin(delta) + Mathf.Cos(phi) * Mathf.Cos(delta) * Mathf.Cos(h);
        float altitude = Mathf.Asin(Mathf.Clamp(sinAlt, -1f, 1f)) * Mathf.Rad2Deg;

        // 3. Азимут (Atan2 — секрет плавности без прыжков)
        float y = Mathf.Sin(h);
        float x = Mathf.Cos(h) * Mathf.Sin(phi) - Mathf.Tan(delta) * Mathf.Cos(phi);
        float azimuth = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

        _sunLight.transform.localRotation = Quaternion.Euler(altitude, 180f - azimuth, 0f);
    }

public void UpdateSunIntensity()
{
    // 1. Извлекаем высоту солнца (X)
    float altitude = _sunLight.transform.localEulerAngles.x;
    if (altitude > 180) altitude -= 360;

    float finalLux = 0f;
    
    // Физические константы
    const float SolarConstant = 130000f; // Интенсивность за пределами атмосферы
    const float AtmosphereThickness = 0.78f; // Прозрачность воздуха (0.7-0.8 для Европы)
    const float DawnGlow = 200f; // Рассеянный свет неба в 4 утра

    if (altitude > 0)
    {
        // Вычисляем оптическую массу воздуха (Air Mass)
        // Чем ниже солнце, тем больше "слоев" атмосферы оно пробивает
        float sinAlt = Mathf.Max(Mathf.Sin(altitude * Mathf.Deg2Rad), 0.01f);
        float airMass = 1.0f / sinAlt;

        // Экспоненциальное затухание: свет "вязнет" в атмосфере
        // Это дает нелинейный, сочный рост яркости после рассвета
        finalLux = SolarConstant * Mathf.Pow(AtmosphereThickness, airMass);
    }
    else if (altitude > -6f)
    {
        // Сумерки (Твои 4:00 AM здесь)
        // В KCD в это время работает только "купол" неба. 
        // Мы плавно подводим яркость к моменту восхода.
        float twilightT = (altitude + 6f) / 6f; 
        finalLux = Mathf.Lerp(0f, DawnGlow, Mathf.SmoothStep(0, 1, twilightT));
    }

    _sunLight.intensity = finalLux;
}


public void UpdateSunTemperature()
{
    // 1. Извлекаем высоту (X)
    float altitude = _sunLight.transform.localEulerAngles.x;
    if (altitude > 180) altitude -= 360;

    float finalKelvin = 6500f;

    // 2. Логика спектральных фаз
    if (altitude <= 0 && altitude > -7f)
    {
        // 4:00 AM (Blue Hour)
        // В KCD небо в это время экстремально холодное. 
        // Мы уходим в 15000K-20000K, чтобы тени стали "звеняще" синими.
        float t = (altitude + 7f) / 7f; 
        finalKelvin = Mathf.Lerp(20000f, 5500f, Mathf.Pow(t, 0.4f)); 
    }
    else if (altitude > 0 && altitude < 12f)
    {
        // Восход (Golden Hour)
        // Как только край солнца касается горизонта, температура падает до 1900K.
        // Это создает мгновенный "взрыв" тепла на лицах персонажей.
        float t = altitude / 12f;
        finalKelvin = Mathf.Lerp(1900f, 4800f, Mathf.SmoothStep(0, 1, t));
    }
    else
    {
        // День (Standard Daylight)
        float t = Mathf.Clamp01((altitude - 12f) / 30f);
        finalKelvin = Mathf.Lerp(4800f, 6500f, t);
    }

    _sunLight.colorTemperature = finalKelvin;
}

public void UpdateSunColorFilter()
{
    float altitude = _sunLight.transform.localEulerAngles.x;
    if (altitude > 180) altitude -= 360;

    // По умолчанию чистый белый (Hex: #FFFFFF)
    Color finalFilter = Color.white; 

    if (altitude <= 0 && altitude > -7f)
    {
        // 4:00 AM (Гражданские сумерки)
        // Имитируем "стальной" оттенок неба Богемии.
        // Hex: #B0BBFF
        float t = (altitude + 7f) / 7f;
        finalFilter = Color.Lerp(new Color(0.69f, 0.73f, 1f), Color.white, t);
    }
    else if (altitude > 0 && altitude < 15f)
    {
        // Восход (Золотой час)
        // Резкое поглощение синего. Свет становится "плотным".
        // Hex: #FF9D5E (Насыщенный рассветный)
        float t = altitude / 15f;
        Color dawnColor = new Color(1f, 0.61f, 0.37f);
        finalFilter = Color.Lerp(dawnColor, Color.white, Mathf.SmoothStep(0, 1, t));
    }

    _sunLight.color = finalFilter;
}


// МЕТОД ЛУНЫ (ВЫЗЫВАЕТСЯ ОТДЕЛЬНО)
// МЕТОД ЛУНЫ (True KCD Style)
private void UpdateMoonRotation(float timeOfDay)
{
    if (_moonLight == null) return;

    // Параметры те же, что у солнца
    float solarNoon = 12.83f;   
    float latitude = 50f; 
    float declination = 20f; 

    // Считаем положение СОЛНЦА математически
    float hrAngle = (timeOfDay - solarNoon) * 15f; 
    float phi = latitude * Mathf.Deg2Rad;
    float delta = declination * Mathf.Deg2Rad;
    float h = hrAngle * Mathf.Deg2Rad;

    float sinAlt = Mathf.Sin(phi) * Mathf.Sin(delta) + Mathf.Cos(phi) * Mathf.Cos(delta) * Mathf.Cos(h);
    float sunAlt = Mathf.Asin(Mathf.Clamp(sinAlt, -1f, 1f)) * Mathf.Rad2Deg;

    float y = Mathf.Sin(h);
    float x = Mathf.Cos(h) * Mathf.Sin(phi) - Mathf.Tan(delta) * Mathf.Cos(phi);
    float sunAz = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

    // ПЕРЕВОРОТ ДЛЯ ЛУНЫ (Оппозиция)
    // Чтобы луна была над горизонтом, когда солнце под ним:
    float moonAltitude = -sunAlt; 
    // Чтобы луна была на западе, когда солнце на востоке:
    float moonAzimuth = sunAz + 180f; 

    // Применяем вращение. 180f - moonAzimuth сохраняет систему координат
    _moonLight.transform.localRotation = Quaternion.Euler(moonAltitude, 180f - moonAzimuth, 0f);
}

    private void UpdateMoon(DayNightController controller, float timeOfDay)
    {
        if (_moonLight == null) return;

        float normalizedTime = ((timeOfDay + 12f) % 24f) / 24f;

        float moonAngle = 360f * normalizedTime * controller.moonSpeedMultiplier + controller.moonStartAngle;

        _moonLight.transform.eulerAngles = new Vector3(moonAngle, 0f, 0f) ;


        // Луна всегда включена но с разной интенсивностью
        float intensity = CalculateMoonIntensity(timeOfDay);
        _moonLight.intensity = intensity * controller.moonIntensity;




        _moonLight.enabled = intensity > 0.01f;
        _moonLight.colorTemperature = controller.nightSunTemperature;
    }

    private float CalculateMoonIntensity(float timeOfDay)
    {

            HDAdditionalLightData mn = _moonLight.GetComponent<HDAdditionalLightData>();

        if (mn != null)
        {
            if (timeOfDay >= 4f && timeOfDay <= 8f)
            {
                mn.sunIntensity = Mathf.Lerp(10000f, 100f, (timeOfDay - 4f) / (8f - 4f));//Mathf.Lerp(controller.nightSunTemperature, controller.sunriseSunTemperature, (timeOfDay - SUNRISE_START) / (SUNRISE_END - SUNRISE_START));
            }
            else if (timeOfDay > 8f && timeOfDay <= 17)
            {
                mn.sunIntensity = 100f;
            }

            else if (timeOfDay >= 17f && timeOfDay <= 24f)
            {
                mn.sunIntensity = Mathf.Lerp(100f, 10000f, (timeOfDay - 17f) / (24f - 17f));
            }
            else
            {
                mn.sunIntensity  = 10000f;
            }
        }

        return 0.15f;
    }

    private void UpdateSky(DayNightController controller, float timeOfDay)
    {
        if (_sky == null) return;

        //float sunIntensity = CalculateSunIntensity(controller, timeOfDay);

        if ((timeOfDay > SUNSET_START && timeOfDay < SUNSET_END) ||
            (timeOfDay > SUNRISE_START && timeOfDay < SUNRISE_END))
        {

        }



        _sky.spaceRotation.value = new Vector3(0f, _starRotation, 0f);
        // Звезды видны только глубокой ночью
        float starIntensity = 0f;//(timeOfDay > 20f || timeOfDay < 7f) ? controller.starIntensity : 0f;
        if (timeOfDay > 19.5f && timeOfDay <= 20.5)
        {
            starIntensity = Mathf.Lerp(0f, controller.starIntensity / 2f, (timeOfDay - 19.5f) / (20.5f - 19.5f));
        }
        else if (timeOfDay > 20.5f && timeOfDay <= 24f)
        {
            starIntensity = Mathf.Lerp(controller.starIntensity / 2f, controller.starIntensity, (timeOfDay - 20.5F) / (24f - 20.5f));
        }
        else if (timeOfDay < 4.4f)
        {
            starIntensity = controller.starIntensity;
        }
        else if (timeOfDay > 4.4f)
        {
            starIntensity = Mathf.Lerp(controller.starIntensity, 0f, (timeOfDay - 4.4f) / (7f - 4.4f));
        }

        _sky.spaceEmissionMultiplier.value = starIntensity;
        
    }
}*/