using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

[ExecuteAlways]
public class ContactShadowsController : MonoBehaviour
{
    [Header("Core References")]
    public VolumeProfile profileOrdinary;
    public DayNightController dayNight;

public AnimationCurve ordinaryDaySL;
public AnimationCurve ordinaryDayDSF;
public AnimationCurve ordinaryDayTS;
public AnimationCurve ordinaryDayFD;
public AnimationCurve ordinaryDayRB;
public AnimationCurve ordinaryDayOpacity;


    private ContactShadows _contactShadowsOrdinary;

    private void OnEnable() => CacheComponents();

    private void CacheComponents()
    {
        if (profileOrdinary == null) return;
        profileOrdinary.TryGet(out _contactShadowsOrdinary);

        ordinaryDaySL = new AnimationCurve(
            new Keyframe(12f, 0.15f)
        );

        ordinaryDayDSF = new AnimationCurve(
            new Keyframe(12f, 0.5f)
        ); 

        ordinaryDayTS = new AnimationCurve(
            new Keyframe(12f, 0.15f)
        );   

        ordinaryDayFD = new AnimationCurve(
            new Keyframe(12f, 5f)
        ); 

        ordinaryDayRB = new AnimationCurve(
            new Keyframe(12f, 0.2f)
        );   

        ordinaryDayOpacity = new AnimationCurve(
            new Keyframe(12f, 0.79f)
        );
    }

    public void Update()
    {
        if (profileOrdinary == null || dayNight == null) return;
        
        // Перестраховка для редактора
        if (_contactShadowsOrdinary == null) CacheComponents();

       // UpdateContactShadowsOrdinary(dayNight.timeOfDay);
    }

public void UpdateContactShadowsOrdinary(float time)
{
    if (_contactShadowsOrdinary == null) return;


    _contactShadowsOrdinary.length.Override(ordinaryDaySL.Evaluate(time));
    _contactShadowsOrdinary.distanceScaleFactor.Override(ordinaryDayDSF.Evaluate(time));

    //_contactShadowsOrdinary.maxDistance.Override(100);
    
    _contactShadowsOrdinary.thicknessScale.Override(ordinaryDayTS.Evaluate(time));
    _contactShadowsOrdinary.fadeDistance.Override(ordinaryDayFD.Evaluate(time)); // Fade Out в инспекторе
    _contactShadowsOrdinary.sampleCount = 32; 

    _contactShadowsOrdinary.rayBias.Override(ordinaryDayRB.Evaluate(time)); 
    
    _contactShadowsOrdinary.fadeInDistance.Override(0f); 
    
    
    _contactShadowsOrdinary.opacity.Override(ordinaryDayOpacity.Evaluate(time));
}

}