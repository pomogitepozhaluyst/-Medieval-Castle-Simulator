using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class CinematicColorController : MonoBehaviour
{
    public DayNightController dayNight;
    public VolumeProfile profileClear;
    public VolumeProfile profileCloudy;
    public VolumeProfile profileRainy;
    public VolumeProfile profileStormy;

    private LiftGammaGain _lggClear;
    private LiftGammaGain _lggCloudy;
    private LiftGammaGain _lggRainy;
    private LiftGammaGain _lggStorm;
    private ShadowsMidtonesHighlights _smhClear;
    private ShadowsMidtonesHighlights _smhCloudy;
    private ShadowsMidtonesHighlights _smhRainy;
    private ShadowsMidtonesHighlights _smhStorm;

[Header("Gradients (Цвет)")]
    public Gradient liftGrad;
    public Gradient gammaGrad;
    public Gradient gainGrad;

    [Header("Weights (Плотность и Пелена)")]
    public AnimationCurve liftWeight;  // Управляет чернотой теней
    public AnimationCurve gammaWeight; // Управляет плотностью средних тонов
    public AnimationCurve gainWeight;  // Убирает белую пелену
    public AnimationCurve liftW; // Кривая для параметра .w (яркость/вес)

[Header("Gradients (Цвет)")]
    private Gradient shadowsGrad;
    private Gradient midtonesGrad;
    private Gradient highlightsGrad;



private AnimationCurve shWeightCurve;
private AnimationCurve midWeightCurve;
private AnimationCurve hiWeightCurve;
private AnimationCurve shEndCurve;
private AnimationCurve hiStartCurve;
    private void OnEnable() => CacheComponents();

    private void CacheComponents()
    {
        if (profileClear != null) profileClear.TryGet(out _lggClear);
        if (profileCloudy != null ) profileCloudy.TryGet(out _lggCloudy);
        if (profileRainy != null) profileRainy.TryGet(out _lggRainy);
        if (profileStormy != null) profileStormy.TryGet(out _lggStorm);

        if (profileClear != null) profileClear.TryGet(out _smhClear);
        if (profileCloudy != null) profileCloudy.TryGet(out _smhCloudy);
        if (profileRainy != null) profileRainy.TryGet(out _smhRainy);
        if (profileStormy != null) profileStormy.TryGet(out _smhStorm);

        //SetupLgg();
        //SetupSmh();
    }

void SetupLgg()
{
    // --- 1. ЦВЕТОВЫЕ ГРАДИЕНТЫ (Node: LiftGammaGain) ---
    
    // ТЕНИ (Lift): #0B0E14 (Глубокий индиго). 
    // Дает четкие контуры и плотность в арках.
    Color sCol = new Color(0.04f, 0.05f, 0.08f); 
    
    // СРЕДНИЕ ТОНА (Gamma): #E6EEF5 (Чистый нейтральный). 
    // Этот оттенок делает камень стен естественным, убирая "грязную" желтизну.
    Color mCol = new Color(0.9f, 0.93f, 0.96f);

    // СВЕТА (Gain): #D1B68A (Золотистый песок). 
    // Мягкий закатный свет без красных артефактов.
    Color hCol = new Color(0.82f, 0.71f, 0.54f);

    liftGrad = new Gradient();
    liftGrad.SetKeys(new GradientColorKey[] { 
        new GradientColorKey(new Color(0.4f, 0.45f, 0.5f), 0.5f), 
        new GradientColorKey(sCol, 0.79f), // Пик в 19:00
        new GradientColorKey(Color.black, 1f) 
    }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

    gammaGrad = new Gradient();
    gammaGrad.SetKeys(new GradientColorKey[] { 
        new GradientColorKey(Color.white, 0.5f), 
        new GradientColorKey(mCol, 0.79f), 
        new GradientColorKey(Color.white, 1f) 
    }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

    gainGrad = new Gradient();
    gainGrad.SetKeys(new GradientColorKey[] { 
        new GradientColorKey(Color.white, 0.5f), 
    }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

    // --- 2. КРИВЫЕ ВЕСОВ (ПАРАМЕТРЫ .W) ---
    
    // Lift: Придает теням вес, не превращая их в уголь.
    liftWeight = new AnimationCurve();
    liftWeight.AddKey(0.5f, 0.0f);
    liftWeight.AddKey(0.79f, 0.035f); 
    liftWeight.AddKey(1f, 0.0f);

    // Gamma: Главный инструмент против "молока". 
    // Отрицательный вес (-0.045) вычищает пелену со стен.
    gammaWeight = new AnimationCurve();
    gammaWeight.AddKey(0.5f, 0.0f);
    gammaWeight.AddKey(0.79f, -0.045f); 
    gammaWeight.AddKey(1f, 0.0f);

    // Gain: Создает яркие, солнечные акценты на верхушках башен.
    gainWeight = new AnimationCurve();
    gainWeight.AddKey(0.5f, 0.23f);
    gainWeight.AddKey(0.79f,  0.23f); 
    gainWeight.AddKey(1f,  0.23f);
}


void SetupSmh()
{
    // --- 1. ГРАДИЕНТЫ (Перенастроены на холод для компенсации желтизны) ---

    // Shadows: Усиливаем синий, чтобы тени «резали» желтый свет.
    shadowsGrad = new Gradient();
    shadowsGrad.SetKeys(new GradientColorKey[] {
        new GradientColorKey(new Color(0.6f, 0.65f, 0.9f), 0.0f),
        new GradientColorKey(new Color(0.7f, 0.75f, 0.9f), 0.5f),   // Чистый день
        new GradientColorKey(new Color(0.65f, 0.7f, 0.95f), 0.66f), // 16:00 — Максимальный холод в тенях
        new GradientColorKey(new Color(0.8f, 0.75f, 0.9f), 0.79f),  // Вечер
        new GradientColorKey(new Color(0.6f, 0.65f, 0.9f), 1.0f)
    }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

    // Midtones: В 16:00 принудительно уходим в голубоватый, чтобы стены не желтели.
    midtonesGrad = new Gradient();
    midtonesGrad.SetKeys(new GradientColorKey[] {
        new GradientColorKey(new Color(0.8f, 0.85f, 1.0f), 0.0f),
        new GradientColorKey(new Color(1.0f, 1.0f, 1.0f), 0.5f),
        new GradientColorKey(new Color(0.9f, 0.95f, 1.1f), 0.66f),  // 16:00 — Голубой фильтр для стен
        new GradientColorKey(new Color(1.0f, 0.98f, 0.95f), 0.79f), 
        new GradientColorKey(new Color(0.8f, 0.85f, 1.0f), 1.0f)
    }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

    // Highlights: Золото появляется ТОЛЬКО к 19:00. В 16:00 оно еще нейтрально-белое.
    highlightsGrad = new Gradient();
    highlightsGrad.SetKeys(new GradientColorKey[] {
        new GradientColorKey(new Color(0.8f, 0.9f, 1.1f), 0.0f),
        new GradientColorKey(new Color(1.0f, 1.0f, 1.0f), 0.5f),
        new GradientColorKey(new Color(1.0f, 1.1f, 1.2f), 0.66f),   // 16:00 — Холодные блики
        new GradientColorKey(new Color(1.8f, 1.3f, 0.7f), 0.79f),   // 19:00 — Золото только тут
        new GradientColorKey(new Color(0.8f, 0.9f, 1.1f), 1.0f)
    }, new GradientAlphaKey[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(1f, 1f) });

    // --- 2. КРИВЫЕ ВЕСОВ ---
    shWeightCurve = new AnimationCurve(new Keyframe(0.5f, 0.04f));
    midWeightCurve = new AnimationCurve(new Keyframe(0.5f, 0.0f), new Keyframe(0.66f, -0.05f), new Keyframe(0.79f, -0.02f));
    hiWeightCurve = new AnimationCurve(new Keyframe(0.5f, 0.05f), new Keyframe(0.66f, 0.1f), new Keyframe(0.79f, 0.2f));

    // --- 3. ДИНАМИЧЕСКИЕ ГРАНИЦЫ ---
    shEndCurve = new AnimationCurve(new Keyframe(0.5f, 0.3f), new Keyframe(0.66f, 0.35f), new Keyframe(0.79f, 0.35f));
    hiStartCurve = new AnimationCurve(new Keyframe(0.5f, 0.55f), new Keyframe(0.66f, 0.65f), new Keyframe(0.79f, 0.55f));
}
    public void Update()
    {
        if (dayNight == null) return;
        CacheComponents();

        float time = dayNight.timeOfDay;
        //UpdateLggClear(time);
        //UpdateLggOrdinary(time);
        //UpdateLggRainy(time);
        //UpdateLggStorm(time);
        //UpdateSmhClear(time);
        //UpdateSmhOrdinaryDay(time);
        //UpdateSmhRainy(time);
        //UpdateSmhStorm(time);
    }

public void UpdateLggClear(float time)
{
    if (_lggClear == null) return;

    Vector4 targetLift = new Vector4(1.0f, 1.0f, 1.0f, 0.0f);
    Vector4 targetGain = new Vector4(1.0f, 1.0f, 1.0f, 0.0f);

    if (time >= 6f && time < 20f)
    {
        float intensity = 1f - Mathf.Abs(time - 12f) / 8f;
        intensity = Mathf.Clamp01(intensity);

        // В LGG Lift отвечает за самую-самую черноту. 
        // В 12:00 чуть-чуть придавливаем для глубины.
        targetLift = new Vector4(0.99f, 0.99f, 1.01f, -0.01f * intensity);
        targetGain = new Vector4(1.02f, 1.01f, 1.0f, 0.02f * intensity); 
    }
    else // НОЧЬ
    {
        targetLift = new Vector4(0.95f, 0.95f, 1.05f, -0.02f);
        targetGain = new Vector4(0.85f, 0.85f, 1.0f, -0.03f);
    }

    _lggClear.lift.Override(targetLift);
    _lggClear.gain.Override(targetGain);
}
public void UpdateSmhClear(float time)
{
    if (_smhClear == null) return;

    // Базовые значения
    float shEnd = 0.3f; 
    float hiStart = 0.55f;
    Vector4 targetShadows = new Vector4(1f, 1f, 1f, 0f);
    Vector4 targetMidtones = new Vector4(1f, 1f, 1f, 0f);
    Vector4 targetHighlights = new Vector4(1f, 1f, 1f, 0f);

    if (time >= 6f && time < 20f)
    {
        // Интенсивность (пик в 12:00)
        float intensity = 1f - Mathf.Abs(time - 12f) / 8f;
        intensity = Mathf.Clamp01(intensity);

        // ДИНАМИЧЕСКИЕ ГРАНИЦЫ
        // В полдень (intensity = 1) тени очень узкие (0.15), чтобы не пачкать камни.
        // К вечеру (intensity -> 0) тени расширяются (0.35), становясь мягче.
        shEnd = Mathf.Lerp(0.35f, 0.15f, intensity);
        hiStart = Mathf.Lerp(0.5f, 0.8f, intensity);

        // ЦВЕТА
        // Shadows: Синий подтон неба (#D1DBF0)
        targetShadows = new Vector4(1.0f, 1.02f, 1.08f, -0.07f * intensity);
        // Midtones: Чистый известняк
        targetMidtones = new Vector4(1.02f, 1.0f, 0.98f, 0f);
        // Highlights: Солнечный блеск
        targetHighlights = new Vector4(1.05f, 1.04f, 1.02f, 0.05f * intensity);
    }
    else // НОЧЬ
    {
        shEnd = 0.45f; // Ночью границы максимально размыты
        hiStart = 0.35f;
        targetShadows = new Vector4(0.95f, 0.95f, 1.15f, -0.05f);
        targetHighlights = new Vector4(1.0f, 1.0f, 1.2f, 0.02f);
    }

    _smhClear.shadowsEnd.Override(shEnd);
    _smhClear.highlightsStart.Override(hiStart);
    _smhClear.shadows.Override(targetShadows);
    _smhClear.midtones.Override(targetMidtones);
    _smhClear.highlights.Override(targetHighlights);
}
public void UpdateLggOrdinary(float time)
{
    if (_lggCloudy == null) return;

    // --- МАТЕМАТИЧЕСКИЕ ВЕСА (Кривые без рывков) ---
    
if (_lggCloudy == null) return;
    float t = time/ 24f;
// Получаем цвета из градиентов
        Color lC = liftGrad.Evaluate(t);
        Color mC = gammaGrad.Evaluate(t); // По умолчанию используем белый/нейтральный
        Color gnC = gainGrad.Evaluate(t);

        // Собираем финальные векторы
        // Lift.w (liftWeight) прорисовывает детали в тенях
        //_lggCloudy.lift.Override(new Vector4(lC.r, lC.g, lC.b, liftWeight.Evaluate(t)));
        
        // Gamma.w держим небольшим для четкости текстур камня
        //_lggCloudy.gamma.Override(new Vector4(mC.r, mC.g, mC.b, gammaWeight.Evaluate(t)));
        
        // Gain.w (gainWeight) борется с пересветом и пеленой
        _lggCloudy.gain.Override(new Vector4(gnC.r, gnC.g, gnC.b, gainWeight.Evaluate(t)));
}
public void UpdateSmhOrdinaryDay(float time)
{
    if (_smhCloudy == null) return;
    float t = time / 24f;

    // Node: ShadowsMidtonesHighlights
    
    // 1. Shadows
    Color sC = shadowsGrad.Evaluate(t);
    _smhCloudy.shadows.Override(new Vector4(sC.r, sC.g, sC.b, shWeightCurve.Evaluate(t)));

    // 2. Midtones
    /*Color mC = midtonesGrad.Evaluate(t);
    _smhCloudy.midtones.Override(new Vector4(mC.r, mC.g, mC.b, midWeightCurve.Evaluate(t)));

    // 3. Highlights
    Color hC = highlightsGrad.Evaluate(t);
    _smhCloudy.highlights.Override(new Vector4(hC.r, hC.g, hC.b, hiWeightCurve.Evaluate(t)));

    // 4. Ranges
    _smhCloudy.shadowsEnd.Override(shEndCurve.Evaluate(t));
    _smhCloudy.highlightsStart.Override(hiStartCurve.Evaluate(t));*/
}
public void UpdateLggRainy(float time)
{
    if (_lggRainy == null) return;

    Vector4 targetLift;
    Vector4 targetGain;

    // ДЕНЬ (6:00 - 20:00)
    if (time >= 6f && time < 20f)
    {
        float t = Mathf.Clamp01(1f - Mathf.Abs(time - 13f) / 7f);

        // Днем оставляем чуть-чуть "влажного воздуха" в w (0.02)
        targetLift = new Vector4(1.0f, 1.0f, 1.0f, Mathf.Lerp(0.01f, 0.02f, t));
        targetGain = new Vector4(0.95f, 0.95f, 1.0f, Mathf.Lerp(0.01f, -0.02f, t)); 
    }
    // НОЧЬ (21:00) — ИСПРАВЛЕНО: больше никакой синей заливки
    else
    {
        // Lift делаем нейтральным (1.0). Параметр w (0.001) — это почти чистый черный.
        // Это не даст экрану стать синим квадратом.
        targetLift = new Vector4(1.0f, 1.0f, 1.0f, 0.001f); 
        
        // Синий цвет (#1F2A3D) даем только в Gain. 
        // Это подсветит небо и грани замка, не трогая глубокие тени.
        targetGain = new Vector4(0.5f, 0.6f, 0.8f, 0.0f); 
    }

    _lggRainy.lift.Override(targetLift);
    _lggRainy.gain.Override(targetGain);
    _lggRainy.gamma.Override(new Vector4(1f, 1f, 1f, 0f));
}
public void UpdateSmhRainy(float time)
{
    if (_smhRainy == null) return;

    float shEnd;
    float hiStart;
    Vector4 targetShadows;
    Vector4 targetMidtones;
    Vector4 targetHighlights;

    if (time >= 6f && time < 20f)
    {
        shEnd = 0.45f; hiStart = 0.35f;
        float t = Mathf.Clamp01(1f - Mathf.Abs(time - 13f) / 7f);

        targetShadows = new Vector4(1.0f, 1.0f, 1.05f, Mathf.Lerp(-0.02f, -0.08f, t));
        targetMidtones = new Vector4(1.0f, 1.0f, 1.0f, 0.0f);
        targetHighlights = new Vector4(1.1f, 1.1f, 1.2f, Mathf.Lerp(0.02f, 0.1f, t));
    }
    // НОЧЬ — Возвращаем объем замку
    else
    {
        shEnd = 0.25f; // Делаем тени очень короткими и глубокими
        hiStart = 0.5f;

        // Уводим Shadows в минус (-0.05), чтобы углы бойниц были реально черными
        targetShadows = new Vector4(1.0f, 1.0f, 1.0f, -0.05f);
        targetMidtones = new Vector4(1.0f, 1.0f, 1.0f, 0.0f);
        
        // Highlights — это наш основной "свет" ночью. Делаем его ярко-синим.
        // Это создаст эффект луны, бьющей по мокрым крышам.
        targetHighlights = new Vector4(0.8f, 0.9f, 1.3f, 0.08f);
    }

    _smhRainy.shadowsEnd.Override(shEnd);
    _smhRainy.highlightsStart.Override(hiStart);
    _smhRainy.shadows.Override(targetShadows);
    _smhRainy.midtones.Override(targetMidtones);
    _smhRainy.highlights.Override(targetHighlights);
}

public void UpdateLggStorm(float time)
{
    if (_lggStorm == null) return;

    Vector4 targetLift;
    Vector4 targetGain;

    if (time >= 6f && time < 20f)
    {
        float t = (time >= 6f && time < 12f) ? (time - 6f) / 6f : (20f - time) / 8f;

        // LIFT: Нейтральнее по цветам, чем в Rainy, чтобы тени казались гуще.
        // Оставляем микро-оффсет для "воздуха".
        targetLift = new Vector4(1.0f, 1.0f, 1.02f, 0.015f * t);
        
        // GAIN: "Грязный стальной" #8A90A0. 
        // Прибиваем яркость неба сильнее, чем в Rainy.
        targetGain = new Vector4(0.8f, 0.82f, 0.9f, -0.08f * t);
    }
    else // Ночь шторма (самая темная)
    {
        // Почти ноль в Lift.w, чтобы тени были по-настоящему черными.
        targetLift = new Vector4(1.0f, 1.0f, 1.0f, 0.005f);
        // Gain без минуса в w, чтобы не схлопнуть картинку.
        targetGain = new Vector4(0.45f, 0.5f, 0.65f, 0.0f);
    }

    _lggStorm.lift.Override(targetLift);
    _lggStorm.gain.Override(targetGain);
}
public void UpdateSmhStorm(float time)
{
    if (_smhStorm == null) return;

    // Границы сужаем чуть сильнее, чем в Rainy, чтобы добавить драматизма
    float shEnd = 0.4f;
    float hiStart = 0.45f;

    Vector4 targetShadows;
    Vector4 targetMidtones;
    Vector4 targetHighlights;

    if (time >= 6f && time < 20f)
    {
        float t = (time >= 6f && time < 12f) ? (time - 6f) / 6f : (20f - time) / 8f;

        // SHADOWS: Резкие, глубокие тени.
        targetShadows = new Vector4(0.95f, 0.95f, 1.05f, -0.1f * t);
        
        // MIDTONES: Камень темнеет от ливня (#707580).
        targetMidtones = new Vector4(0.9f, 0.92f, 1.0f, -0.08f * t);
        
        // HIGHLIGHTS: Максимальный блеск мокрого камня.
        targetHighlights = new Vector4(1.25f, 1.25f, 1.4f, 0.12f * t);
    }
    else // Ночь
    {
        shEnd = 0.25f;
        hiStart = 0.6f;
        targetShadows = new Vector4(1.0f, 1.0f, 1.0f, -0.06f);
        targetMidtones = new Vector4(0.85f, 0.85f, 0.95f, -0.02f);
        targetHighlights = new Vector4(0.9f, 1.0f, 1.3f, 0.05f);
    }

    _smhStorm.shadowsEnd.Override(shEnd);
    _smhStorm.highlightsStart.Override(hiStart);
    _smhStorm.shadows.Override(targetShadows);
    _smhStorm.midtones.Override(targetMidtones);
    _smhStorm.highlights.Override(targetHighlights);
}

    private void OnValidate()
    {
        if (!Application.isPlaying) Update();
    }
}