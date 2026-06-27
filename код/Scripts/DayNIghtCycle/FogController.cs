using System.Numerics;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public enum WeatherState { Clear, Cloudy, Rainy, Stormy }

[ExecuteAlways]
public class FogController : MonoBehaviour
{
    public DayNightController dayNight;
    public WeatherState currentState = WeatherState.Clear;

    [Header("Volumes")]
    public VolumeProfile profileClear;
    public VolumeProfile profileCloudy;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;
    private Gradient tintGrad;
    // Ссылки на компоненты внутри профиля Clear
    private Fog _clearFog;
    private Fog _cloudyFog;
    private Fog _rainyFog;
    private Fog _stormyFog;
    
private AnimationCurve ordinaryDayFAD;
private AnimationCurve ordinaryDayBH;
private AnimationCurve ordinaryDayMH;
    private void OnEnable() => CacheComponents();
    void Awake()
    {
        CacheComponents();
    }
    private void CacheComponents()
    {
        // Кэшируем только если ссылки пусты (один раз при запуске или изменении профайла)
        if (profileClear != null ) {profileClear.TryGet(out _clearFog);}
        if (profileCloudy != null) profileCloudy.TryGet(out _cloudyFog);
        if (profileRainy != null ) profileRainy.TryGet(out _rainyFog);
        if (profileStormy != null) profileStormy.TryGet(out _stormyFog);

        ordinaryDayFAD = new AnimationCurve(
            new Keyframe(7f, 400f),
            new Keyframe(12f, 2000f),
            new Keyframe(20f, 400f)
        );

        ordinaryDayBH = new AnimationCurve(
            new Keyframe(7f, 10f),
            new Keyframe(12f, -56f),
            new Keyframe(12f, 0f)
        );
        ordinaryDayMH = new AnimationCurve(
            new Keyframe(7f, 120f),
            new Keyframe(12f, 333f),
            new Keyframe(12f, 106f)
        );

    /*    tintGrad = new Gradient();
        tintGrad.SetKeys(new GradientColorKey[] { 
            new GradientColorKey(Color.white, 0.5f), 
        }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });*/
    }

    void Update()
    {
        if (dayNight == null) return;

        // Обновляем параметры для профиля Clear (если он хоть немного активен)
        RefreshAllSystems();
    }

    private void OnValidate()
        {
            // Чтобы в редакторе изменения были видны мгновенно при перемещении ползунка времени
            // или смене типа погоды, мы игнорируем плавность и ставим веса сразу.
            if (!Application.isPlaying)
            {
                RefreshAllSystems();
            }
        }

    public void RefreshAllSystems()
    {
        if (dayNight == null) return;

        // 2. Обновляем параметры профилей
        float time = dayNight.timeOfDay;
        //UpdateClearFog(time);
        UpdateOrdinaryDayFog(time);
       // UpdateRainyFog(time);
       // UpdateStormyFog(time);
    }



void UpdateClearFog(float time)
{
    // 1. Физическая плотность (Mean Free Path)
    // В KCD 2 утром свет должен "вязнуть" в воздухе.
    // 350 метров — это очень плотно, идеально для "световых мечей" (God Rays).
    // Мы используем плавную кривую, чтобы туман достигал пика в 7:00 и таял к 10:30.
    float morningFactor = Mathf.Max(0, 1.0f - Mathf.Abs(time - 7.0f) / 2.5f);
    float targetDist = Mathf.Lerp(6000f, 350f, morningFactor);
    _clearFog.meanFreePath.Override(targetDist);

    // 2. Геометрия "Слоистости" (Height Fog) - Главный секрет KCD
    // В Богемии туман всегда прижат к земле (ground fog). 
    // Замок на холме должен быть ВЫШЕ тумана, смотря на него сверху вниз.
    // BaseHeight -10 (ниже ландшафта), MaxHeight 25 (очень низкий, стелющийся слой).
    _clearFog.baseHeight.Override(-10f);
    _clearFog.maximumHeight.Override(Mathf.Lerp(15f, 40f, morningFactor));

    // 3. Анизотропия (Scattering)
    // В KCD 2 экстремально высокая анизотропия (0.9+). 
    // Это дает эффект "ослепления" при взгляде на солнце через туман.
    // Замок превращается в мощный темный силуэт, залитый светом.
    _clearFog.anisotropy.Override(0.92f);

    // 4. Грязная оптика (Albedo)
    // Забудь про чистые цвета. В KCD туман имеет оттенок пыли и влаги.
    // Утром: "Песочная охра" (золотистый с каплей серого).
    // Днем: "Глубокая лазурь" (но только на горизонте).
    Color kcdMorningGold = new Color(0.88f, 0.75f, 0.52f); 
    Color kcdDayHaze = new Color(0.65f, 0.78f, 0.95f);
    _clearFog.albedo.Override(Color.Lerp(kcdDayHaze, kcdMorningGold, morningFactor));

    // 5. Взаимодействие с Global Illumination
    // Чтобы туман был как в KCD 2, он должен "съедать" свет в тенях.
    // Убедись, что Fog Occlusion включен в профиле, здесь мы фиксируем его влияние.
}

void UpdateOrdinaryDayFog(float time)
{


    if (_cloudyFog != null) 
    {
        // 1. Mean Free Path (Дистанция видимости)
        // В пасмурный день видимость ограничена, но не критично. 
        // 1200-1500 метров создают ощущение "влажного воздуха".
        //_cloudyFog.meanFreePath.Override(1350f);
        _cloudyFog.meanFreePath.Override(ordinaryDayFAD.Evaluate(time));
        // 2. Base Height & Max Height (Высота)
        // В отличие от ясного дня, в пасмурную погоду дымка не стелется по земле,
        // а заполняет всё пространство до самых облаков.
        _cloudyFog.baseHeight.Override(ordinaryDayBH.Evaluate(time));    // Начинается глубоко снизу
        _cloudyFog.maximumHeight.Override(ordinaryDayMH.Evaluate(time)); // Уходит высоко вверх, имитируя низкое небо
        //cloudyFog.tint.Override(new Color(91f/255f*2, 191f/255f*2, 187f/255f*2)); // Уходит высоко вверх, имитируя низкое небо

        // 3. Global Anisotropy (Рассеивание)
        // Ставим низкое значение. Лучей (God Rays) быть не должно, 
        // свет должен равномерно "заливать" туман со всех сторон.
        //_cloudyFog.anisotropy.Override(0.25f);

        // 4. Color (Albedo)
        // Цвет должен быть нейтрально-серым, чуть холодным. 
        // Это уберет "солнечную" теплоту из атмосферы.
        //_cloudyFog.albedo.Override(new Color(0.65f, 0.68f, 0.72f));

        // 5. Ambient Light Probe Dimmer
        // В пасмурную погоду туман поглощает больше света.
        // Если есть параметр Fog Dimmer в HDRP, его стоит чуть поднять.
    }
}


void UpdateRainyFog(float time)
{


    if (_rainyFog != null) 
    {
        // 1. Mean Free Path (Дистанция видимости)
        // В сильный дождь видимость падает до 400-500 метров. 
        // Это создает эффект "пелены", когда дальние башни замка едва видны.
        _rainyFog.meanFreePath.Override(450f);

        // 2. Base Height & Max Height (Высота)
        // Дождь идет из облаков, поэтому туман должен быть везде. 
        // Убираем ограничение по высоте, чтобы он заполнял всё пространство.
        _rainyFog.baseHeight.Override(-100f);
        _rainyFog.maximumHeight.Override(1500f); 

        // 3. Global Anisotropy (Рассеивание)
        // Ставим почти на 0. В дождь свет абсолютно хаотичен. 
        // Это уберет любые намеки на направленные лучи.
        _rainyFog.anisotropy.Override(0.05f);

        // 4. Color (Albedo)
        // Цвет "грязного неба" — темно-серый с небольшим уходом в синеву. 
        // Это заставит замок выглядеть холодным и неприветливым.
        _rainyFog.albedo.Override(new Color(0.38f, 0.42f, 0.45f));

        // 5. Fog Global Lighting Multiplier
        // В KCD во время дождя сцена сильно темнеет. 
        // Если в компоненте есть Fog Dimmer, ставим его на 0.5-0.7.
    }
}

void UpdateStormyFog(float time)
{


    if (_stormyFog != null) 
    {
        // 1. Mean Free Path (Критическая видимость)
        // В шторм видимость падает до 150-250 метров. 
        // Это заставляет игрока чувствовать себя зажатым, замок почти исчезает вдали.
        _stormyFog.meanFreePath.Override(200f);

        // 2. Base Height & Max Height (Всепоглощающая мгла)
        // Штормовой фронт не имеет границ. Туман должен полностью скрывать небо и землю.
        _stormyFog.baseHeight.Override(-200f);
        _stormyFog.maximumHeight.Override(2000f); 

        // 3. Global Anisotropy (Нулевое направление)
        // Свет должен быть полностью дезориентирован. Никаких лучей, только мрак.
        _stormyFog.anisotropy.Override(0.0f);

        // 4. Color (Albedo)
        // "Свинцовое небо" — глубокий темно-серый, почти черный с коричневатым или синим оттенком.
        // Это создает грязную, тяжелую атмосферу.
        _stormyFog.albedo.Override(new Color(0.15f, 0.16f, 0.18f));

        // 5. Fog Lighting (Взаимодействие со светом)
        // В HDRP можно подкрутить Indirect Lighting Controller, чтобы тени стали черными.
    }
}

}