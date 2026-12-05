
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraController : MonoBehaviour
{
    float CameraDistance = 20f;
    float CameraAngle = 25f;
    float Offset = 3f;
    Quaternion DroneCameraRot = Quaternion.Euler(25, 90, 0);
    Vector3 OvCameraPosition;
    Quaternion OvCameraRotation = Quaternion.Euler(90, 90, 0);
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        transform.rotation = DroneCameraRot;

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 DronePosition = DroneController.CurrentPosition;

        OvCameraPosition =  new Vector3(DronePosition.x, 100f, DronePosition.z);
        if (Keyboard.current.zKey.isPressed)
        {
            transform.position = OvCameraPosition;
            transform.rotation = OvCameraRotation;

            return;
        }
        transform.rotation = DroneCameraRot;
        Vector3 CameraPosition = new Vector3(DronePosition.x - CameraDistance, DronePosition.y + CameraDistance * math.sin(CameraAngle * Mathf.Deg2Rad) - Offset, DronePosition.z);

        transform.position = CameraPosition;
    }
}
