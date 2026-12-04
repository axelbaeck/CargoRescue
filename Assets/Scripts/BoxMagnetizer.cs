
using System.Runtime.CompilerServices;

using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoxMagnetizer : MonoBehaviour
{
    GameObject Magnet;
    float MinimumDistance = 10f;
    float Scalar = 50f;
    bool IsAttached;
    Rigidbody rb;
    BoxCollider bc;
    Rigidbody Mrb;

    private FixedJoint joint;
    private Vector3 offset;
    private Quaternion attachedRotation;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bc = GetComponent<BoxCollider>();
        bc.isTrigger = true;

        Magnet = GameObject.FindGameObjectWithTag("Magnet");

        rb = GetComponent<Rigidbody>();
        Mrb = Magnet.gameObject.GetComponent<Rigidbody>();

        rb.isKinematic = false;
        rb.useGravity = true;

        IsAttached = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!MagnetControl.IsActive)
        {
            if (IsAttached)
            {
                Destroy(joint);

                IsAttached = false;
                MagnetControl.HasCargo = false;
            }
            return;
        }
        
        if (Magnet == null || rb == null || Mrb == null)
        {
            return;
        }

        
        if (IsAttached)
        {
            return;
        }

        Vector3 Direction = Magnet.transform.position - transform.position;

        float Distance = Direction.magnitude;

        if (Distance > MinimumDistance)
        {
            return;
        }
        //Debug.Log((Direction.normalized * Scalar * (1 / Mathf.Pow(Distance, 3))).magnitude);

        Vector3 Force = Direction.normalized * Scalar * (1 / Mathf.Pow(Distance, 3));

        rb.AddForce(Force);
        Mrb.AddForce(-Force);
    
    }

    

    void OnTriggerEnter(Collider collision)
    {
        
        if (collision.CompareTag("Magnet") && !IsAttached && MagnetControl.IsActive)
        {
            joint = gameObject.AddComponent<FixedJoint>();
            joint.connectedBody = Mrb;

            IsAttached = true;
            MagnetControl.HasCargo = true;
        }
    }
}


