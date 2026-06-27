using UnityEngine;

public enum RainIntensity { Light, Medium, Heavy, Extreme }

public class RainController : MonoBehaviour
{
    [Header("Rain Settings")]
    public RainIntensity currentRainIntensity = RainIntensity.Light;
    
    private ParticleSystem rainParticleSystem;
    private ParticleSystem splashParticleSystem;
    private ParticleSystem mistParticleSystem;
    private GameObject rainGO;
    private GameObject splashGO;
    private GameObject mistGO;

    void Start()
    {
        CreateRainParticles();
        SetRainIntensity(currentRainIntensity);
    }

    private void CreateRainParticles()
    {
        CreateMainRain();
        CreateSplashParticles();
        CreateMistParticles();
    }

    private void CreateMainRain()
    {
        // Основной дождь - длинные прямые линии
        rainGO = new GameObject("MainRain");
        rainGO.transform.SetParent(this.transform);
        rainGO.transform.localPosition = new Vector3(0, 20, 0); // Высоко над сценой
        
        rainParticleSystem = rainGO.AddComponent<ParticleSystem>();
        var main = rainParticleSystem.main;
        var emission = rainParticleSystem.emission;
        var shape = rainParticleSystem.shape;
        var renderer = rainParticleSystem.GetComponent<ParticleSystemRenderer>();

        // Основные настройки
        main.loop = true;
        main.startLifetime = 1.5f;
        main.startSpeed = 30f;
        main.startSize = 0.02f;
        main.gravityModifier = 2.5f; // Сильная гравитация для быстрого падения
        main.maxParticles = 20000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Форма - очень широкий и плоский конус
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 2f; // Очень маленький угол для прямых линий
        shape.radius = 0.1f;
        shape.length = 50f;

        // Эмиссия
        emission.rateOverTime = 2000f;

        // Настройка рендера для длинных тонких линий
        renderer.renderMode = ParticleSystemRenderMode.Stretch;
        renderer.velocityScale = 0.3f;
        renderer.lengthScale = 2f;
        renderer.normalDirection = 1f;

        // Создаем материал для дождя
        var material = new Material(Shader.Find("Particles/Standard Unlit"));
        material.color = new Color(0.9f, 0.9f, 1f, 0.8f);
        renderer.material = material;
    }

    private void CreateSplashParticles()
    {
        // Брызги при ударе о поверхности
        splashGO = new GameObject("RainSplash");
        splashGO.transform.SetParent(this.transform);
        splashGO.transform.localPosition = new Vector3(0, 0.1f, 0); // Чуть выше земли
        
        splashParticleSystem = splashGO.AddComponent<ParticleSystem>();
        var main = splashParticleSystem.main;
        var emission = splashParticleSystem.emission;
        var shape = splashParticleSystem.shape;
        var renderer = splashParticleSystem.GetComponent<ParticleSystemRenderer>();
        var collision = splashParticleSystem.collision;

        // Основные настройки
        main.loop = true;
        main.startLifetime = 0.3f;
        main.startSpeed = 2f;
        main.startSize = 0.02f;
        main.gravityModifier = 0.3f;
        main.maxParticles = 5000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Форма - коробка на уровне земли
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(50f, 0.5f, 50f);

        // Коллизии для реалистичных брызг
        collision.enabled = true;
        collision.type = ParticleSystemCollisionType.World;
        collision.mode = ParticleSystemCollisionMode.Collision3D;
        collision.collidesWith = LayerMask.GetMask("Default");
        collision.dampen = 0.5f;
        collision.bounce = 0.2f;

        // Материал для брызг
        var material = new Material(Shader.Find("Particles/Standard Unlit"));
        material.color = new Color(0.8f, 0.8f, 1f, 0.6f);
        renderer.material = material;
    }

    private void CreateMistParticles()
    {
        // Туман/водяная пыль для сильного дождя
        mistGO = new GameObject("RainMist");
        mistGO.transform.SetParent(this.transform);
        mistGO.transform.localPosition = new Vector3(0, 2, 0);
        
        mistParticleSystem = mistGO.AddComponent<ParticleSystem>();
        var main = mistParticleSystem.main;
        var emission = mistParticleSystem.emission;
        var shape = mistParticleSystem.shape;
        var renderer = mistParticleSystem.GetComponent<ParticleSystemRenderer>();

        // Основные настройки
        main.loop = true;
        main.startLifetime = 3f;
        main.startSpeed = 0.5f;
        main.startSize = 0.5f;
        main.gravityModifier = 0.1f;
        main.maxParticles = 1000;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // Форма - сфера
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 25f;

        // Материал для тумана
        var material = new Material(Shader.Find("Particles/Standard Unlit"));
        material.color = new Color(0.7f, 0.7f, 0.8f, 0.3f);
        renderer.material = material;
    }

    public void SetRainIntensity(RainIntensity intensity)
    {
        currentRainIntensity = intensity;
        
        if (rainParticleSystem == null) return;

        var rainMain = rainParticleSystem.main;
        var rainEmission = rainParticleSystem.emission;
        var splashEmission = splashParticleSystem.emission;
        var mistEmission = mistParticleSystem.emission;
        var mistMain = mistParticleSystem.main;

        switch (intensity)
        {
            case RainIntensity.Light:
                // Легкий дождь - редкие капли
                rainEmission.rateOverTime = 800f;
                rainMain.startSpeed = 25f;
                rainMain.startSize = 0.015f;
                rainMain.gravityModifier = 2f;
                splashEmission.rateOverTime = 20f;
                mistEmission.rateOverTime = 0f;
                break;

            case RainIntensity.Medium:
                // Средний дождь
                rainEmission.rateOverTime = 2000f;
                rainMain.startSpeed = 30f;
                rainMain.startSize = 0.02f;
                rainMain.gravityModifier = 2.5f;
                splashEmission.rateOverTime = 100f;
                mistEmission.rateOverTime = 50f;
                mistMain.startSize = 0.3f;
                break;

            case RainIntensity.Heavy:
                // Сильный дождь
                rainEmission.rateOverTime = 5000f;
                rainMain.startSpeed = 35f;
                rainMain.startSize = 0.025f;
                rainMain.gravityModifier = 3f;
                splashEmission.rateOverTime = 300f;
                mistEmission.rateOverTime = 200f;
                mistMain.startSize = 0.5f;
                break;

            case RainIntensity.Extreme:
                // Ливень
                rainEmission.rateOverTime = 10000f;
                rainMain.startSpeed = 40f;
                rainMain.startSize = 0.03f;
                rainMain.gravityModifier = 3.5f;
                splashEmission.rateOverTime = 800f;
                mistEmission.rateOverTime = 500f;
                mistMain.startSize = 0.8f;
                break;
        }

        UpdateRainSystems();
    }

    private void UpdateRainSystems()
    {
        // Всегда включаем основной дождь
        rainParticleSystem.Play();
        splashParticleSystem.Play();
        
        // Туман включаем только для среднего и сильного дождя
        if (currentRainIntensity >= RainIntensity.Medium)
            mistParticleSystem.Play();
        else
            mistParticleSystem.Stop();
    }

    public void SetLightRain() => SetRainIntensity(RainIntensity.Light);
    public void SetMediumRain() => SetRainIntensity(RainIntensity.Medium);
    public void SetHeavyRain() => SetRainIntensity(RainIntensity.Heavy);
    public void SetExtremeRain() => SetRainIntensity(RainIntensity.Extreme);

    public void EnableRain(bool enable)
    {
        if (enable)
        {
            UpdateRainSystems();
        }
        else
        {
            rainParticleSystem.Stop();
            splashParticleSystem.Stop();
            mistParticleSystem.Stop();
        }
    }

    // Метод для обновления позиции дождя относительно камеры (вызывать в Update)
    public void UpdateRainPosition(Vector3 cameraPosition)
    {
        if (rainGO != null)
        {
            // Дождь следует за камерой, но остается высоко над ней
            rainGO.transform.position = cameraPosition + new Vector3(0, 20, 0);
            splashGO.transform.position = cameraPosition + new Vector3(0, 0.1f, 0);
            mistGO.transform.position = cameraPosition + new Vector3(0, 2, 0);
        }
    }
}