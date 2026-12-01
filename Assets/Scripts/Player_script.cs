using TMPro;
using UnityEngine;

public class Player_script : MonoBehaviour
{
    [Header("Sensitivity")] // Sensitivity and clamp range
    [SerializeField] private float mouseSens = 2.0f;
    [SerializeField] private float upDownRange = 80.0f;

    [SerializeField] private string MouseXInput = "Mouse X";
    [SerializeField] private string MouseYInput = "Mouse Y";
    private Camera mainCamera;
    private float verticalRotation;

    private void Start()
    {
        mainCamera = Camera.main;
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        HandleRotation();
    }
    void HandleRotation()
    {
        float mouseXRotation = Input.GetAxis(MouseXInput) * mouseSens;
        transform.Rotate(0, mouseXRotation, 0);

        verticalRotation -= Input.GetAxis(MouseYInput) * mouseSens;
        verticalRotation = Mathf.Clamp(verticalRotation, -upDownRange, upDownRange); // Clamps the mouse to not go beyond the vertical limits 
        mainCamera.transform.localRotation = Quaternion.Euler(verticalRotation, 0, 0); // Fixing the camera to the rotations
    }
}
