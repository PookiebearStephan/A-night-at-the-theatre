using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class FullDarkness : MonoBehaviour
{
    [Header("Flashlight Settings (optional)")]
    public bool createFlashlight = true;
    public float flashlightIntensity = 3f;
    public float flashlightRange = 10f;
    public Color flashlightColor = Color.white;

    void Awake()
    {
        // 1️⃣ Disable all active lights
        foreach (var light in FindObjectsOfType<Light>())
            light.enabled = false;

        // 2️⃣ Kill ambient, skybox, and reflections
        RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
        RenderSettings.ambientLight = Color.black;
        RenderSettings.skybox = null;
        RenderSettings.reflectionIntensity = 0f;
        RenderSettings.defaultReflectionMode = UnityEngine.Rendering.DefaultReflectionMode.Custom;
        RenderSettings.customReflection = null;

        // 3️⃣ Disable fog (optional)
        RenderSettings.fog = false;

        // 4️⃣ Clear baked lighting (works in editor or build)
        #if UNITY_EDITOR
        Lightmapping.Clear();
        #endif

        // 5️⃣ Disable emissive materials in scene
        var renderers = FindObjectsOfType<Renderer>();
        foreach (var rend in renderers)
        {
            foreach (var mat in rend.sharedMaterials)
            {
                if (mat != null && mat.IsKeywordEnabled("_EMISSION"))
                {
                    mat.DisableKeyword("_EMISSION");
                    mat.globalIlluminationFlags = MaterialGlobalIlluminationFlags.EmissiveIsBlack;
                    mat.SetColor("_EmissionColor", Color.black);
                }
            }
        }
    }
}