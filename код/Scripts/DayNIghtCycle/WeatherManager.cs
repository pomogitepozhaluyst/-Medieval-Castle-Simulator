using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public enum Weather { clear, some, rain, storm };


public class SimpleWeatherManager : MonoBehaviour
{

    [SerializeField] private Volume clear;
    [SerializeField] private Volume some;
    [SerializeField] private Volume rain;
    [SerializeField] private Volume storm;

    public Weather currentWeather;
    public float maxTimeForWeather = 5f;
    public Weather nextWeather;
    [Range(0f, 1f)]
    public float weatherIntensity = 1f;
    public float timerCurrentWeather;
    public float speedTransaction;

    public DayNightController timeManager;


    public VolumeProfile pbsVolume;

    public Color startColorGroundTint;
    public Color endtColorGroundTint;


    public float maximumRainParticlesInRain = 3000f;

    public float maximumRainParticlesInStorm = 5000f;
    public GameObject rainParticle;

    public Transform player;
    public float upRainOffset = 10f;
    public float rainFollowSpeed = 1f;

    ///public WindControl wind;

    public float minVelocityRain;
    public float maxVelocityRain;
    public float minForceRain;
    public float maxForceRain;
    public float fallingSpeedMin;
    public float fallingSpeedMax;


    float currentWindDirection;
    float nextWindDirection;
    float currentWindStrenght;
    float nextWindStrenght;

    public float minTimeForChangeWindDirectionStrenght;
    public float maxTimeForChangeWindDirectionAndStrenght;
    public float currentTimeForChangeWindDirectionAndStrenght;


    float currentWetness = 0.5f;
    float currentPuddleStranght = 0.5f;
    float currentRippleStranght = 0.5f;



    bool isRain;
    public float rainTime = 0f;
    public float rainPower = 1f;
    public float wetnessFactor = 0.01f;
    public float maxWetness = 0.5f;
    
    public float rippleFactor = 0.01f;
    public float maxRipple = 0.4f;

    public float puddleFactor = 0.01f;
    public float maxPuddle = 0.4f;

    void Start()
    {
    }

    void Update()
    {
        updatVolumes();
        changeWeather();
        /*
         if (currentWeather == Weather.clear)
         {
             physicallyBasedSky.groundTint.value = Color.Lerp(startColorGroundTint, endtColorGroundTint, clear.weight * 1.111f);
         }
         else if (currentWeather == Weather.some)
         {
             physicallyBasedSky.groundTint.value = Color.Lerp(startColorGroundTint, endtColorGroundTint, some.weight * 1.111f);
         }
         else if (currentWeather == Weather.rain)
         {
             physicallyBasedSky.groundTint.value = Color.Lerp(startColorGroundTint, endtColorGroundTint, rain.weight * 1.111f);
         }
         else if (currentWeather == Weather.storm)
         {
             physicallyBasedSky.groundTint.value = Color.Lerp(startColorGroundTint, endtColorGroundTint, storm.weight);
         }*/

        Vector3 newRainPosition = player.position + new Vector3(0f, upRainOffset, 0f);
        transform.position = Vector3.Lerp(transform.position, newRainPosition, rainFollowSpeed * Time.deltaTime);
        changeRainDirection();

        if (isRain)
        {
            rainTime += Time.deltaTime * timeManager.timeSpeed;
        }
        else if (rainTime > 0f)
        {
            rainTime -= Time.deltaTime * timeManager.timeSpeed;
        }


        currentWetness = Mathf.Clamp(wetnessFactor * rainPower * rainTime, 0f, maxWetness);
        currentRippleStranght = Mathf.Clamp(rippleFactor * currentWetness * rainPower, 0f, maxRipple);
        currentPuddleStranght = Mathf.Clamp(puddleFactor * currentWetness, 0f, maxPuddle);

        Shader.SetGlobalFloat("_wetness", currentWetness);
        Shader.SetGlobalFloat("_rippleStrenght", currentRippleStranght);
        Shader.SetGlobalFloat("_puddle_stranght", currentPuddleStranght);   


        if (currentTimeForChangeWindDirectionAndStrenght <= 0f)
        {
            currentTimeForChangeWindDirectionAndStrenght = Random.Range(minTimeForChangeWindDirectionStrenght, maxTimeForChangeWindDirectionAndStrenght);
            //currentTimeForChangeWindDirectionAndStrenght = Random.Range(minTimeForChangeWindDirectionStrenght, maxTimeForChangeWindDirectionAndStrenght);
            //currentWindDirection = wind.windDirection;
            //currentWindStrenght = wind.windGlobalStrengthScale;

            nextWindDirection = Random.Range(0f, 360f);
            nextWindStrenght = Random.Range(0f, 3f);
            to = 0f;

        }
        else
        {
            currentTimeForChangeWindDirectionAndStrenght -= Time.deltaTime;
          //  wind.windDirection = Mathf.Lerp(currentWindDirection, nextWindDirection, to);
          //  wind.windGlobalStrengthScale = Mathf.Lerp(currentWindStrenght, nextWindStrenght, to);

            if (to < 1f)
            {
                to += smoothTo * Time.deltaTime;
            }

        }

    }
    public float smoothTo = 0.01f;


    void changeWeather()
    {
            changeRainIntensity();

            //if (pbsVolume != null) pbsVolume.TryGet(out physicallyBasedSky);
            changeRainDirection();


        if (isRain)
        {

        }

     
    }


    float to = 0f;

    void changeRainIntensity()
    {
            ParticleSystem.EmissionModule rain = rainParticle.GetComponent<ParticleSystem>().emission;
        
        if (currentWeather == Weather.rain)
        {
            float countRainParticles = maximumRainParticlesInRain - maximumRainParticlesInRain / 2f * weatherIntensity;
            rain.rateOverTime = countRainParticles > 0f ? countRainParticles : 0f;
        }
        else if (currentWeather == Weather.rain)
        {
                float countRainParticles = maximumRainParticlesInStorm - maximumRainParticlesInStorm * weatherIntensity;
                rain.rateOverTime = countRainParticles > 0f ? countRainParticles : 0f;
        }
        else {
                rain.rateOverTime = 0f;
        }
    }

    void changeRainDirection()
    {
        ParticleSystem.ForceOverLifetimeModule forceModule = rainParticle.GetComponent<ParticleSystem>().forceOverLifetime;
        //Vector3 windDirection = (Quaternion.Euler(0, wind.windDirection, 0) * Vector3.forward).normalized * wind.windGlobalStrengthScale;
        /*forceModule.x = windDirection.x;
        forceModule.y = windDirection.x;
        forceModule.z = windDirection.x;*/
        //forceModule.x = new ParticleSystem.MinMaxCurve(minForceRain * windDirection.x, maxForceRain * windDirection.x);
        //forceModule.y = new ParticleSystem.MinMaxCurve(minForceRain * windDirection.y, maxForceRain * windDirection.y); 
        //forceModule.z = new ParticleSystem.MinMaxCurve(minForceRain * windDirection.z, maxForceRain * windDirection.z);


        ParticleSystem.VelocityOverLifetimeModule velocityModule = rainParticle.GetComponent<ParticleSystem>().velocityOverLifetime;
        //velocityModule.x = new ParticleSystem.MinMaxCurve(minVelocityRain * windDirection.x, maxVelocityRain * windDirection.x);
        //velocityModule.y = new ParticleSystem.MinMaxCurve(fallingSpeedMin, fallingSpeedMax); 
       // velocityModule.z = new ParticleSystem.MinMaxCurve(minVelocityRain * windDirection.z, maxVelocityRain * windDirection.z);
    }

/*    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            changeRainIntensity();

            //if (pbsVolume != null) pbsVolume.TryGet(out physicallyBasedSky);
            changeRainDirection();

            if (currentWeather == Weather.clear || currentWeather == Weather.some)
            {
                currentRippleStranght = 0f;
                currentPuddleStranght = 0f;

                if (currentWeather == Weather.clear)
                {
                    clear.weight = weatherIntensity;
                    some.weight = 0f;
                    rain.weight = 0f;
                    storm.weight = 0f;
                }
                else
                {
                    clear.weight = 0f;
                    some.weight = weatherIntensity;
                    rain.weight = 0f;
                    storm.weight = 0f;
                }
                currentWetness = 0f;

            }
            else if (currentWeather == Weather.rain)
            {


                clear.weight = 0f;
                some.weight = 0f;
                rain.weight = weatherIntensity;
                storm.weight = 0f;

            }

            else if (currentWeather == Weather.storm)
            {


                clear.weight = 0f;
                some.weight = 0f;
                rain.weight = 0f;
                storm.weight = weatherIntensity;
            }
            
        currentWetness = Mathf.Clamp(wetnessFactor * rainPower * rainTime, 0f, maxWetness);
        currentRippleStranght = Mathf.Clamp(rippleFactor * currentWetness * rainPower, 0f, maxRipple);
        currentPuddleStranght = Mathf.Clamp(puddleFactor * currentWetness, 0f, maxPuddle);

            Shader.SetGlobalFloat("_wetness", currentWetness);
            Shader.SetGlobalFloat("_rippleStrenght", currentRippleStranght);
            Shader.SetGlobalFloat("_puddle_stranght", currentPuddleStranght);  
        }
    }*/
    /*
 public void UpdatePBS(Weather weather)
    {
        if (physicallyBasedSky == null) return;


        if (currentWeather == Weather.clear || currentWeather == Weather.some)
        {
            if (timeManager.timeOfDay > 4.4f && timeManager.timeOfDay < 8f)
            {
                startColorGroundTint = physicallyBasedSky.groundTint.value;
                endtColorGroundTint = GetColorFromHex("#DDAC6F"); // Теплый земляной
            }
            else if (timeManager.timeOfDay > 8f && timeManager.timeOfDay < 17.5f)
            {
                startColorGroundTint = physicallyBasedSky.groundTint.value;
                endtColorGroundTint = GetColorFromHex("#6FAADD"); // Теплый земляной
            }
            else if (timeManager.timeOfDay > 17.5f && timeManager.timeOfDay < 21.4f)
            {
                startColorGroundTint = physicallyBasedSky.groundTint.value;
                endtColorGroundTint = GetColorFromHex("#DDAC6F"); // Теплый земляной
            }
            else
            {
                startColorGroundTint = physicallyBasedSky.groundTint.value;
                endtColorGroundTint = GetColorFromHex("#1c2c3aff");
            }
        }
        else if (currentWeather == Weather.rain)
        {
            startColorGroundTint = physicallyBasedSky.groundTint.value;
            endtColorGroundTint = GetColorFromHex("#DBDBDB");
        }
        else if (currentWeather == Weather.rain)
        {
            startColorGroundTint = physicallyBasedSky.groundTint.value;
            endtColorGroundTint = GetColorFromHex("#DBDBDB");
        }
        else if (currentWeather == Weather.storm)
        {
            startColorGroundTint = physicallyBasedSky.groundTint.value;
            endtColorGroundTint = GetColorFromHex("#9B949F");
        }

    }
*/
    private Color GetColorFromHex(string hex)
    {
        Color color;
        if (ColorUtility.TryParseHtmlString(hex, out color))
        {
            return color;
        }
        return Color.gray; // Fallback цвет
    }



    void updatVolumes()
    {
        //pbsVolume.TryGet<PhysicallyBasedSky>(out physicallyBasedSky);
        
        if (timerCurrentWeather >= maxTimeForWeather)
        {
            timerCurrentWeather = 0f;
            currentWeather = nextWeather;
            weatherIntensity = Random.Range(0.7f, 1f);
            if (currentWeather == Weather.rain)
            {
                int typeRain = Random.Range(0, 1);
                if (typeRain == 0)
                {
                }
                else
                {
                }

            }
            else if (currentWeather == Weather.storm)
            {
                int typeRain = Random.Range(0, 1);
                if (typeRain == 0)
                {
                }
                else
                {
                }
            }

            nextWeather = (Weather)Random.Range(0, 4);
        }
        else
        {
            timerCurrentWeather += Time.deltaTime;
        }

        if ((currentWeather != Weather.clear && clear.weight > 0f) || clear.weight > weatherIntensity)
        {
            clear.weight -= Time.deltaTime * speedTransaction;
        }
        else if (currentWeather == Weather.clear && clear.weight < weatherIntensity)
        {
            clear.weight += Time.deltaTime * speedTransaction;
        }

        if ((currentWeather != Weather.some && some.weight > 0f) || some.weight > weatherIntensity)
        {
            some.weight -= Time.deltaTime * speedTransaction;
        }
        else if (currentWeather == Weather.some && some.weight < weatherIntensity)
        {
            some.weight += Time.deltaTime * speedTransaction;
        }

        if ((currentWeather != Weather.rain && rain.weight > 0f) || rain.weight > weatherIntensity)
        {
            rain.weight -= Time.deltaTime * speedTransaction;
        }
        else if (currentWeather == Weather.rain && rain.weight < weatherIntensity)
        {
            rain.weight += Time.deltaTime * speedTransaction;
        }

        if ((currentWeather != Weather.storm && storm.weight > 0f) || storm.weight > weatherIntensity)
        {
            storm.weight -= Time.deltaTime * speedTransaction;
        }
        else if (currentWeather == Weather.storm && storm.weight < weatherIntensity)
        {
            storm.weight += Time.deltaTime * speedTransaction;
        }  
    }

}