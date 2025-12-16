using UnityEngine;

public class PlayerFlashlight : MonoBehaviour
{
    public Light flashlight;
    public float intensity = 3f;
    public float range = 10f;
    public Color lightColor = Color.white;
    public KeyCode toggleKey = KeyCode.F; // Optional toggle key

    private bool isOn = true;

    void Start()
    {
        // Create flashlight if not assigned
        if (flashlight == null)
        {
            flashlight = new GameObject("Flashlight").AddComponent<Light>();
            flashlight.type = LightType.Spot;
            flashlight.spotAngle = 60f;
            flashlight.transform.parent = transform;
            flashlight.transform.localPosition = new Vector3(0f, 0f, 0.2f);
            flashlight.transform.localRotation = Quaternion.identity;
        }

        flashlight.intensity = intensity;
        flashlight.range = range;
        flashlight.color = lightColor;
        flashlight.enabled = isOn;
    }

    void Update()
    {
        // Optional: Toggle flashlight on/off
        if (Input.GetKeyDown(toggleKey))
        {
            isOn = !isOn;
            flashlight.enabled = isOn;
        }
    }
}
