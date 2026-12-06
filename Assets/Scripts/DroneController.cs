using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class DroneController : MonoBehaviour
{
    float AscendForce = 5f;
    float DecendForce = 3f;
    float Damping = 3f;
    float RotationSpeed = 90f;
    public static float Tilt;

    public static float ActualThrust;

    public static Vector3 CurrentPosition;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Quaternion TargetRotation = Quaternion.identity;

        if (Keyboard.current.upArrowKey.isPressed)
        {
            TargetRotation = Quaternion.Euler(0, 0, -20);
        }
        else if (Keyboard.current.downArrowKey.isPressed)
        {
            TargetRotation = Quaternion.Euler(0, 0, 20);
        }
        else if (Keyboard.current.leftArrowKey.isPressed)
        {
            TargetRotation = Quaternion.Euler(20, 0, 0);
        }
        else if (Keyboard.current.rightArrowKey.isPressed)
        {
            TargetRotation = Quaternion.Euler(-20, 0, 0);
        }

        Quaternion NewRotation = Quaternion.RotateTowards(
            rb.rotation,
            TargetRotation,
            RotationSpeed * Time.fixedDeltaTime
        );

        rb.MoveRotation(NewRotation);

        Vector3 Up = NewRotation * Vector3.up;

        Tilt = Vector3.Dot(Up, Vector3.up);
        float Gravity = Physics.gravity.magnitude;

        if (Tilt > 0.1f)
        {
            float Thrust = Gravity * rb.mass / Tilt;

            if (Keyboard.current.wKey.isPressed)
            {
                Thrust += AscendForce;
            }
            else if (Keyboard.current.sKey.isPressed)
            {
                Thrust -= DecendForce;
            }
            else
            {
                Thrust -= rb.linearVelocity.y * Damping;
            }
            ActualThrust = Thrust;

            rb.AddForce(Up * Thrust);
        }

        CurrentPosition = rb.position;
    }
}
