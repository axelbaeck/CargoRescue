using UnityEngine;
using UnityEngine.InputSystem;

public class DroneValidation : MonoBehaviour
{
    float CalcThrust;
    float MeasuredThrust;
    Rigidbody rb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.bKey.wasPressedThisFrame)
        {
            float Tilt = Vector3.Dot(transform.up, Vector3.up);

            CalcThrust = rb.mass * -Physics.gravity.y / Tilt;
            MeasuredThrust = DroneController.ActualThrust;

            float Error = Mathf.Abs(MeasuredThrust - CalcThrust)
                          / CalcThrust * 100f;

            Debug.Log($"Altitude: {transform.position.y:F4} m");
            Debug.Log($"Tilt angle: {Mathf.Acos(Tilt) * Mathf.Rad2Deg:F2}°");
            Debug.Log($"Calculated thrustforce: {CalcThrust:F4} N");
            Debug.Log($"Measured thrustforce: {MeasuredThrust:F4} N");
            Debug.Log($"Relative error: {Error:F4}%");
        }
        
    }
}
