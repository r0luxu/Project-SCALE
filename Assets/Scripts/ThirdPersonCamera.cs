using UnityEngine;
using UnityEngine.InputSystem;

public class ThirdPersonCamera : MonoBehaviour
{
    public Transform target;

    public float distance = 5f;
    public float height = 2f;
    public float sensitivity = 0.2f;
    public float smoothSpeed = 10f;

    public float minPitch = -30f;
    public float maxPitch = 70f;

    PlayerInputActions input;

    Vector2 lookInput;
    float yaw;
    float pitch;

    void Awake()
    {
        input = new PlayerInputActions();
    }

    void OnEnable()
    {
        input.Enable();

        input.Player.Look.performed += ctx => lookInput = ctx.ReadValue<Vector2>();
        input.Player.Look.canceled += ctx => lookInput = Vector2.zero;
    }

    void OnDisable()
    {
        input.Disable();
    }

    void LateUpdate()
    {
        yaw += lookInput.x * sensitivity;
        pitch -= lookInput.y * sensitivity;

        pitch = Mathf.Clamp(pitch, minPitch, maxPitch);

        Quaternion rotation = Quaternion.Euler(pitch, yaw, 0);

        Vector3 desiredPos =
            target.position
            - rotation * Vector3.forward * distance
            + Vector3.up * height;

        transform.position = desiredPos;

        transform.rotation = rotation;
    }
}