using UnityEngine;

public class DarkRoom : MonoBehaviour
{
    void Start()
    {
        // Disable all Directional Lights (the "sun")
        foreach (var light in FindObjectsOfType<Light>())
        {
            if (light.type == LightType.Directional)
                light.enabled = false;
        }

        // Make ambient lighting completely black
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;

        // Kill reflections and skybox brightness
        RenderSettings.reflectionIntensity = 0f;
        RenderSettings.fog = false;
        
        if (RenderSettings.skybox != null && RenderSettings.skybox.HasProperty("_Tint"))
            RenderSettings.skybox.SetColor("_Tint", Color.black);
    }
}
