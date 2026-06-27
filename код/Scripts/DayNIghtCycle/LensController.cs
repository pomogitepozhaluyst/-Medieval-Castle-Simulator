using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class LensController : MonoBehaviour
{
    [Header("References")]
    public VolumeProfile profileClear;

    [Header("Input (External Speed)")]
    public float externalSpeed = 0f; 
    public float maxSpeedRef = 10f; 

    [Header("Settings - Distortion")]
    [Range(0f, 0.2f)] public float baseDistortion = 0.04f;
    [Range(0f, 0.5f)] public float motionExtraDistortion = 0.06f;

    [Header("Settings - Chromatic Aberration")]
    [Range(0f, 1f)] public float baseAberration = 0.05f;
    [Range(0f, 1f)] public float motionExtraAberration = 0.15f;

    [Header("Settings - Panini Projection")]
    [Range(0f, 1f)] public float paniniDistance = 0.15f;

    [Header("Global")]
    public float smoothness = 3.5f;

    private LensDistortion _lens;
    private ChromaticAberration _chromatic;
    private PaniniProjection _panini;
    
    private float _currentDistIntensity;
    private float _currentAbIntensity;

    private void OnEnable() => CacheComponents();

    private void CacheComponents()
    {
        if (profileClear == null) return;
        profileClear.TryGet(out _lens);
        profileClear.TryGet(out _chromatic);
        profileClear.TryGet(out _panini);
    }

    void Update()
    {
        if (profileClear == null) return;
        CacheComponents();

        // Главный вызов, который собирает всё воедино
        
       // ApplyAllOptics();
    }

    public void ApplyAllOptics()
    {
        float speedFactor = Mathf.Clamp01(externalSpeed / maxSpeedRef);
       /* UpdateLensDistortion(speedFactor);
        UpdateChromaticAberration(speedFactor);
        UpdatePaniniProjection();*/
    }

    // 1. ГЕОМЕТРИЯ: Искажение самой линзы
    private void UpdateLensDistortion(float speedFactor)
    {
        if (_lens == null) return;
        _lens.active = true;

        float targetDist = baseDistortion + (speedFactor * motionExtraDistortion);
        _currentDistIntensity = Mathf.Lerp(_currentDistIntensity, targetDist, Time.deltaTime * smoothness);
        
        _lens.intensity.Override(_currentDistIntensity);
        _lens.scale.Override(1.01f + (_currentDistIntensity * 0.4f));
    }

    // 2. ЦВЕТ: Расслоение спектра по краям
    private void UpdateChromaticAberration(float speedFactor)
    {
        if (_chromatic == null) return;
        _chromatic.active = true;

        float targetAb = baseAberration + (speedFactor * motionExtraAberration);
        _currentAbIntensity = Mathf.Lerp(_currentAbIntensity, targetAb, Time.deltaTime * smoothness);
        
        _chromatic.intensity.Override(_currentAbIntensity);
    }

    // 3. ПРОЕКЦИЯ: Исправление перспективы широкого угла
    private void UpdatePaniniProjection()
    {
        if (_panini == null) return;
        
        _panini.active = paniniDistance > 0.01f;
        _panini.distance.Override(paniniDistance);
        _panini.cropToFit.Override(1f);
    }

    private void OnValidate()
    {
        _lens = null;
        _chromatic = null;
        _panini = null;
        if (!Application.isPlaying) Update();
    }
}