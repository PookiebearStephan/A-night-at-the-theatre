using UnityEngine;

public class TheatreDoor : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f;        // Angle to rotate when opening
    public float openSpeed = 2f;         // Rotation speed

    private bool playerNearby = false;   // Is the player near the door?
    private bool isOpen = false;         // Is the door currently open?
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        // Save initial rotation
        closedRotation = transform.rotation;
        // Calculate open rotation (around Y-axis)
        openRotation = Quaternion.Euler(transform.eulerAngles + new Vector3(0, openAngle, 0));
    }

    void Update()
    {
        // Smooth rotation
        Quaternion targetRotation = isOpen ? openRotation : closedRotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * openSpeed);

        // Check for player input if near
        if (playerNearby && Input.GetKeyDown(KeyCode.E))
        {
            isOpen = !isOpen; // Toggle door state
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Detect player proximity
        if (other.gameObject.name == "MainCamera")
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Player left the trigger
        if (other.gameObject.name == "MainCamera")
        {
            playerNearby = false;
        }
    }
}
