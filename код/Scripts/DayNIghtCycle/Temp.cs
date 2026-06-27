/*
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;

public class RenderDifferenceDebugger : MonoBehaviour
{
    void Update()
    {
        if (Time.frameCount % 30 == 0)
        {
            Debug.Log("=== RENDER DIFFERENCE DEBUG ===");
            
            // Проверяем, в каком режиме мы находимся
            bool isGameView = Camera.current == null;
            Debug.Log($"Mode: {(isGameView ? "GAME VIEW" : "SCENE VIEW")} \n Main Camera targetTexture: {Camera.main.targetTexture} \n Skybox: {RenderSettings.skybox != null} \n Ambient Intensity: {RenderSettings.ambientIntensity}");
            
            // Проверяем основные параметры рендеринга
            //Debug.Log($"Main Camera targetTexture: {Camera.main.targetTexture}");
            //Debug.Log($"Skybox: {RenderSettings.skybox != null}");
            //Debug.Log($"Ambient Intensity: {RenderSettings.ambientIntensity}");
            
            // Проверяем HDRP-specific настройки
            var hdCamera = Camera.main.GetComponent<HDAdditionalCameraData>();
            if (hdCamera != null)
            {
                Debug.Log($"HD Camera ClearColorMode: {hdCamera.clearColorMode}");
                Debug.Log($"HD Camera BackgroundColorHDR: {hdCamera.backgroundColorHDR}");
            }
            
            Debug.Log("=== END DEBUG ===");
        }
    }
}*/