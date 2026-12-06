
using System.Collections.Generic;
using UnityEngine;

public class BoxMagnetizer : MonoBehaviour
{
    GameObject Magnet;
    public static List<GameObject> AttachedBoxes = new List<GameObject>();
    float MinimumDistance = 10f;
    float Scalar = 50f;
    bool IsAttached;
    Rigidbody rb;
    BoxCollider bc;
    Rigidbody Mrb;
    private FixedJoint joint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        bc = GetComponent<BoxCollider>();
        bc.isTrigger = true;

        Magnet = GameObject.FindGameObjectWithTag("Magnet");

        rb = GetComponent<Rigidbody>();
    

        rb.isKinematic = false;
        rb.useGravity = true;

        IsAttached = false;
    }

    GameObject GetMagneticTarget()
    {
        if (AttachedBoxes.Count == 0)
        {
            return Magnet;
        }

        return AttachedBoxes[AttachedBoxes.Count - 1];
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        
        if (!MagnetControl.IsActive)
        {
            if (IsAttached)
            {
                Destroy(joint);
                AttachedBoxes.Remove(gameObject);

                IsAttached = false;
                
            }
            MagnetControl.HasCargo = false;
            return;
        }

        if (IsAttached)
        {
            return;
        }

        GameObject Target = GetMagneticTarget();

        if (Target == null || rb == null) return;

        Mrb = Target.GetComponent<Rigidbody>();

        if (Mrb == null || Mrb == rb) return;

        Vector3 Direction = Mrb.position - rb.position;

        float Distance = Direction.magnitude;

        if (Distance > MinimumDistance)
        {
            return;
        }
        

        Vector3 Force = Direction.normalized * Scalar * (1 / Mathf.Pow(Distance, 2));
        
        rb.AddForce(Force);
        Mrb.AddForce(-Force);
    
    }

    

    void OnTriggerEnter(Collider collision)
    {
        
        if (IsAttached || !MagnetControl.IsActive) return;

        GameObject Target = GetMagneticTarget();

        if (Target == null) return;

        Rigidbody TargetRb = Target.GetComponent<Rigidbody>();

        if (TargetRb == null || TargetRb == rb) return;

        if (collision.attachedRigidbody != TargetRb) return;

        joint = gameObject.AddComponent<FixedJoint>();
        joint.connectedBody = TargetRb;

        IsAttached = true;

        AttachedBoxes.Add(gameObject);

        MagnetControl.HasCargo = true;
    }
}


