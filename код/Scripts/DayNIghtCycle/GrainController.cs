using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class GrainController : MonoBehaviour
{
    public DayNightController dayNight;
    public VolumeProfile profileClear;
    public VolumeProfile profileOrdinary;
    private FilmGrain _grainOrdinary;

    private void OnEnable() => CacheComponents();

    private void CacheComponents()
    {
        if (profileOrdinary != null) 
            profileOrdinary.TryGet(out _grainOrdinary);
    }

    public void Update()
    {
        if (dayNight == null ) return;
        CacheComponents();

        //UpdateGrainOrdinary(dayNight.timeOfDay);
    }


public void UpdateGrainOrdinary(float time)
{
    if (_grainOrdinary == null) return;

    // Снижаем интенсивность. 0.12f — это порог, когда зерно почти исчезает для глаза,
    // но все еще выполняет работу по сглаживанию градиентов (дизеринг).
    float intensityDay = 0.12f; 
    float intensityNight = 0.08f; 

    float dayT = Mathf.Max(0, Mathf.Cos((time - 12f) * Mathf.PI / 12f));
    float currentIntensity = Mathf.Lerp(intensityNight, intensityDay, dayT);

    _grainOrdinary.intensity.Override(currentIntensity);
    
    // Response: Увеличиваем до 0.8f. 
    // Это заставит зерно проявляться в основном в ярких участках (небо) 
    // и почти уберет его из средних тонов (стены замка), где оно тебя раздражает.
    _grainOrdinary.response.Override(0.8f);
    
    // Оставляем Medium2, так как оно самое стабильное.
    _grainOrdinary.type.Override(FilmGrainLookup.Medium2); 
}
    

}