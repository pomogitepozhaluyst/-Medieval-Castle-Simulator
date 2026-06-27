using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class MicroShadowsController : MonoBehaviour
{
    [Header("Core References")]
    public VolumeProfile profileOrdinary;
    public DayNightController dayNight;

public AnimationCurve ordinaryDayMSOpaqueCurve;


    private MicroShadowing _microShadowsOrdinary;
    private ScreenSpaceAmbientOcclusion _ssaoOrdinary;

    private void OnEnable() => CacheComponents();

    private void CacheComponents()
    {
        if (profileOrdinary == null) return;
        profileOrdinary.TryGet(out _microShadowsOrdinary);
        profileOrdinary.TryGet(out _ssaoOrdinary);


        ordinaryDayMSOpaqueCurve = new AnimationCurve(
            new Keyframe(7.5f, 0.38f),
            new Keyframe(12f, 0.74f),
            new Keyframe(20f, 0.52f)
        );

    }

    public void Update()
    {
        if (profileOrdinary == null || dayNight == null) return;
        
        // Перестраховка для редактора
        CacheComponents();

        UpdateMicroShadowsOrdinary(dayNight.timeOfDay);
        //UpdateSSAOOrdinary(dayNight.timeOfDay);
    }

public void UpdateSSAOOrdinary(float time)
{
    if (_ssaoOrdinary == null) return;

    float dayT = Mathf.Max(0, Mathf.Cos((time - 12f) * Mathf.PI / 12f));

    _ssaoOrdinary.quality.Override((int)ScalableSettingLevelParameter.Level.High);
    
    // Агрессивные настройки для "веса" башен
    _ssaoOrdinary.intensity.Override(Mathf.Lerp(1.2f, 1.8f, dayT));
    _ssaoOrdinary.radius.Override(1.5f); // Узкий радиус = четкая "грязь" в углах
    _ssaoOrdinary.directLightingStrength.Override(1.0f); // Работает даже на ярком солнце
    
    _ssaoOrdinary.temporalAccumulation.Override(true);
    _ssaoOrdinary.ghostingReduction.Override(0.8f);
}

    public void UpdateMicroShadowsOrdinary(float time)
{
    if (_microShadowsOrdinary == null) return;

    //float dayT = Mathf.Max(0, Mathf.Cos((time - 12f) * Mathf.PI / 12f));

    // --- ПАРАМЕТРЫ ---
    // Intensity: 0.8 - 1.0 днем для четкости камня. 
    // Снижаем до 0.4 - 0.5 ночью, чтобы не "перечернить" текстуры.
    //float targetIntensity = Mathf.Lerp(0.5f, 1.0f, dayT);

    _microShadowsOrdinary.enable.Override(true);
    _microShadowsOrdinary.opacity.Override(ordinaryDayMSOpaqueCurve.Evaluate(time));
}


}
