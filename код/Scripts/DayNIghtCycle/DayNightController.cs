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
    
    new Keyframe(6f, 5000f),    

    
    new Keyframe(12f, 110000f), 

    
    new Keyframe(18f, 5000f),
    

   
    

    new Keyframe(24f, 0f)
);
temperatureCurve = new AnimationCurve(
    new Keyframe(0f, 2200f),

    new Keyframe(4.0f, 2500f),
    new Keyframe(4.5f, 5000f),

    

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
                new Keyframe(0f, 8000f),     
                new Keyframe(3f, 8500f),     
                new Keyframe(5f, 9000f),     
                new Keyframe(6f, 9000f),     
                new Keyframe(18f, 9000f),     
                new Keyframe(21f, 8500f),    
                new Keyframe(24f, 8000f)
            );


            shadowDimmerCurve = new AnimationCurve(
                new Keyframe(5f, 0.9f), 
                new Keyframe(12f, 0.9f), 
                new Keyframe(20f, 1f)
            );

            angularDiameterCurve = new AnimationCurve(
                new Keyframe(7f, 3.1f),      
                new Keyframe(12f, 0.5f),    
                new Keyframe(20, 1f)     
                
            );
            flareSizeCurve = new AnimationCurve(
                new Keyframe(4f, 0.4f),      
                new Keyframe(12f, 1.44f),    
                new Keyframe(20, 1.5f)     
                
            );

            flareFallowCurve = new AnimationCurve(
                new Keyframe(5f, 4f),      
                new Keyframe(12f, 4f),    
                new Keyframe(20, 5.6f)     
                
            );


            tint = new Gradient();
            tint.SetKeys(
                new GradientColorKey[] { 
                    new(new Color32(10, 12, 20, 255), 0.0f),  
                    new(new Color32(26, 24, 43, 255), 0.25f), 
                    new(new Color32(58, 68, 89, 255), 0.5f),  
                    new(new Color32(31, 35, 46, 255), 0.75f), 
                    new(new Color32(10, 12, 20, 255), 1.0f)   
                },
                new GradientAlphaKey[] { new(1.0f, 0.0f), new(1.0f, 1.0f) }
            );

            moonStrengthCurve = new AnimationCurve(
                new Keyframe(0f, 1f),       
                new Keyframe(5f, 0.5f),     
                new Keyframe(7f, 0f),       
                new Keyframe(18f, 0f),      
                new Keyframe(20f, 0.6f),    
                new Keyframe(24f, 1f)       
            );



            UpdateLighting();
            FindAnyObjectByType<ExposureController>()?.Update();
           
          
          
            FindAnyObjectByType<FogController>()?.RefreshAllSystems();
         
        
         
         
        
        
        
        
          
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
            
            
        }
        UpdateMoonRotation();
        UpdateMoonIntensity();
        
    }

private void UpdateSunAngle()
{
    if (sunLight == null) return;

    float latitude = 50f;          
    float declination = 19f;       
    float solarNoon = 13f;         

    float phi = latitude * Mathf.Deg2Rad;
    float delta = declination * Mathf.Deg2Rad;

    
    float hourAngle = (timeOfDay - solarNoon) * 15f;
    float h = hourAngle * Mathf.Deg2Rad;

    
    float sinAltitude =
        Mathf.Sin(phi) * Mathf.Sin(delta) +
        Mathf.Cos(phi) * Mathf.Cos(delta) * Mathf.Cos(h);

    float altitude = Mathf.Asin(Mathf.Clamp(sinAltitude, -1f, 1f)) * Mathf.Rad2Deg;

    
    float y = Mathf.Sin(h);
    float x = Mathf.Cos(h) * Mathf.Sin(phi) - Mathf.Tan(delta) * Mathf.Cos(phi);

    float azimuth = Mathf.Atan2(y, x) * Mathf.Rad2Deg;

    
    sunLight.transform.rotation =
        Quaternion.Euler(altitude, 180f - azimuth, 0f);
}

private void UpdateMoonRotation()
{
    if (moonLight == null) return;

    float latitude = 50f;
    float solarNoon = 12.83f;

    
    float moonRiseOffset = 0f;

    
    float moonHrAngle = (timeOfDay - solarNoon) * 15f - 180f + moonRiseOffset;

    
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

    
 
    

    
    
    
}
public void UpdateMoonShadows() 
    {
        if (moonLight == null) return;

        
        float strength = moonStrengthCurve.Evaluate(timeOfDay);
        float bias = moonBiasCurve.Evaluate(timeOfDay);

        
        moonLight.shadowStrength = strength;
        moonLight.shadowBias = bias;
        moonLight.shadowNormalBias = bias * 3f;
        
    }

}