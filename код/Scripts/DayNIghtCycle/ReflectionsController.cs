using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class ReflectionsController : MonoBehaviour
{
    public VolumeProfile profile;
    public DayNightController dayNight;

    [Header("SSR Logic (KCD 2 Style)")]
    public float dayMinSmoothness = 0.9f;
    public float nightMinSmoothness = 0.4f;

    [Header("Weather Impact")]
    [Range(0f, 1f)] public float wetness = 0f;

    private ScreenSpaceReflection _ssr;

    private void OnEnable() => CacheComponents();
    private void OnValidate() => CacheComponents();

    private void CacheComponents()
    {
        if (profile == null) return;
        profile.TryGet(out _ssr);
    }
/*
    public void Update()
    {
        if (dayNight == null || _ssr == null) { CacheComponents(); return; }

        float time = dayNight.timeOfDay;
        float nightFactor = Mathf.Clamp01(Mathf.Abs(time - 12f) / 6f);
        nightFactor = Mathf.SmoothStep(0, 1, nightFactor);


        // 1. Твой рабочий float для минимальной гладкости
        float baseSmooth = Mathf.Lerp(dayMinSmoothness, nightMinSmoothness, nightFactor);
        _ssr.minSmoothness = Mathf.Lerp(baseSmooth, 0.1f, wetness);

        // 2. Smoothness Fade Start (параметр со скрина)
        // В KCD 2 это дает мягкий переход отражений на стыке материалов
        _ssr.smoothnessFadeStart = Mathf.Lerp(0.9f, 0.6f, wetness);

        // 3. Accumulation Factor (параметр со скрина)
        _ssr.accumulationFactor.value = Mathf.Lerp(0.75f, 0.95f, nightFactor);

        // 4. Отражение неба и алгоритм (параметры из доков и скрина)
        _ssr.reflectSky.value = true;
        _ssr.usedAlgorithm.value = ScreenSpaceReflectionAlgorithm.PBRAccumulation;

        // 5. Screen Fade Size (параметр со скрина)
        _ssr.screenFadeDistance.value = 0.2f; 
    }*/
}