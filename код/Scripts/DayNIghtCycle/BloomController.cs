using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class BloomController : MonoBehaviour
{
    public DayNightController dayNight;
    
    [Header("Profiles")]
    public VolumeProfile profileClear;
    public VolumeProfile profileOrdinary;
    private Bloom _bloomOrdinary;

    private void OnEnable() => CacheComponents();

    private void CacheComponents()
    {
        if (profileOrdinary != null) 
            profileOrdinary.TryGet(out _bloomOrdinary);
    }

     public void Update()
    {
        if (dayNight == null || profileClear == null) return;
        CacheComponents();

        float time = dayNight.timeOfDay;
        //UpdateBloomOrdinary(time);
        // Та же экспозиция для синхронизации: 13.0 (день), 1.5 (ночь)
        //float timeRad = (time - 6f) / 12f * Mathf.PI;
        //float currentExposure = Mathf.Lerp(1.5f, 13.0f, Mathf.Clamp01(Mathf.Sin(timeRad)));

        //ApplyBloom(currentExposure, time);
    }

    public void UpdateBloomOrdinary(float time)
    {
        if (_bloomOrdinary == null) return;

        // --- ПАРАМЕТРЫ ВНУТРИ ---
        float intensityDay = 0.4f;
        float intensityNight = 0.05f;

        float thresholdDay = 1.15f;
        float thresholdNight = 1.0f;

        // Scatter (замена diffusion): 
        // В URP значение обычно от 0 до 1. 0.7 - это "золотая середина".
        float scatterDay = 0.7f; 
        float scatterNight = 0.5f;

        // --- ЛОГИКА ---
        float dayT = Mathf.Max(0, Mathf.Cos((time - 12f) * Mathf.PI / 12f));

        float currentIntensity = Mathf.Lerp(intensityNight, intensityDay, dayT);
        float currentThreshold = Mathf.Lerp(thresholdNight, thresholdDay, dayT);
        float currentScatter = Mathf.Lerp(scatterNight, scatterDay, dayT);

        _bloomOrdinary.intensity.Override(currentIntensity);
        _bloomOrdinary.threshold.Override(currentThreshold);
        
        // Пробуем применить Scatter
        _bloomOrdinary.scatter.Override(currentScatter); 
        
        _bloomOrdinary.tint.Override(new Color(1f, 0.98f, 0.95f)); 
    }
/*
    private void ApplyBloom(float exposure, float time)
    {
        if (_bloom == null) return;

        _bloom.active = true;

        // 1. DYNAMIC THRESHOLD (Порог)
        // Ночью (низкая экспозиция) порог ниже (0.7), чтобы факелы и окна светились.
        // Днем (высокая экспозиция) порог выше (1.2), чтобы не превращать мир в кашу.
        float threshold = Mathf.Lerp(0.7f, 1.2f, Mathf.InverseLerp(1.5f, 13f, exposure));
        _bloom.threshold.Override(threshold);

        // 2. DYNAMIC SCATTER (Рассеивание)
        // В 7 утра (наш пик тумана) свет сильнее рассеивается в воздухе.
        float morningFactor = Mathf.Max(0, 1.0f - Mathf.Abs(time - 7.0f) / 2.5f);
        float scatter = Mathf.Lerp(0.65f, 0.82f, morningFactor);
        _bloom.scatter.Override(scatter);

        // 3. INTENSITY (Интенсивность)
        // В KCD 2 это значение очень деликатное. Никогда не делай его "ядерным".
        _bloom.intensity.Override(0.18f);

        // 4. TINT
        // Придаем свечению чуть теплый, солнечный оттенок (золотистый песок).
        _bloom.tint.Override(new Color(1f, 0.97f, 0.94f));
    }
*/
    private void OnValidate()
    {
        _bloomOrdinary = null;
        if (!Application.isPlaying) Update();
    }
}