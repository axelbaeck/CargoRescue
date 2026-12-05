using UnityEngine.InputSystem;
using UnityEngine;

public class MagnetControl : MonoBehaviour
{
    Quaternion DesiredRotation;
    float MagnetRotationSpeed = 10f;
    public static bool HasCargo = false;
    public static bool IsActive;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        DesiredRotation = transform.rotation;
        IsActive = true;
    }

    // Update is called once per frame
    void Update()
    {
        if (transform.rotation != DesiredRotation)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, DesiredRotation, MagnetRotationSpeed);
        }

        if (Keyboard.current.spaceKey.wasReleasedThisFrame)
        {
            if (IsActive)
            {
                IsActive = false;
            } else
            {
                IsActive = true;
            }
        }
    }
}
