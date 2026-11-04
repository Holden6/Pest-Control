using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerLook : MonoBehaviour
{
    public InputActionReference lookInputAction;
    public float mouseSensitivity = 3f;
    public float minXRotation = -65f;
    public float maxXRotation = 85f;
    public Transform cameraAnchor;
    float baseSensitivity;

    float xRotation = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        baseSensitivity = mouseSensitivity;
    }

    void Update()
    {
        mouseSensitivity = baseSensitivity * PlayerPrefs.GetFloat("MouseSensitivity", 1f);
        Vector2 mouseInput = lookInputAction.action.ReadValue<Vector2>();
        float mouseX = mouseInput.x * mouseSensitivity;
        float mouseY = mouseInput.y * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, minXRotation, maxXRotation);

        cameraAnchor.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.Rotate(Vector3.up * mouseX);
    }
}
