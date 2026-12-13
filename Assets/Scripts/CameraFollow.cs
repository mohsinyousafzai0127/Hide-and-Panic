using UnityEngine;

// Third-person camera that orbits the player with the mouse.
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;          // drag Player here
    [SerializeField] private float distance = 5f;       // how far behind the player
    [SerializeField] private float height = 1.6f;       // aim point above the player's feet
    [SerializeField] private float mouseSensitivity = 2f;
    [SerializeField] private float minPitch = -10f;
    [SerializeField] private float maxPitch = 60f;
    [SerializeField] private LayerMask obstacleMask;    // set to Obstacle so walls don't block the view

    private float yaw;
    private float pitch = 20f;

    void Start()
    {
        // Hide and lock the mouse cursor while playing
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        yaw = target.eulerAngles.y;
    }

    // LateUpdate runs after the player has moved, so the camera never jitters
    void LateUpdate()
    {
        if (Time.timeScale == 0f) return;   // game is over: stop rotating the camera
        yaw += Input.GetAxis("Mouse X") * mouseSensitivity;
        pitch -= Input.GetAxis("Mouse Y") * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0f);
        Vector3 focusPoint = target.position + Vector3.up * height;
        Vector3 desiredPos = focusPoint - rotation * Vector3.forward * distance;

        // If a wall is between the player and the camera, move the camera closer
        RaycastHit hit;
        if (Physics.Linecast(focusPoint, desiredPos, out hit, obstacleMask))
            desiredPos = hit.point + hit.normal * 0.2f;

        transform.position = desiredPos;
        transform.rotation = rotation;
    }
}