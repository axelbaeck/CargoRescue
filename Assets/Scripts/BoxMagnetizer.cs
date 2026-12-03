using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;

public class BoxMagnetizer : MonoBehaviour
{
    GameObject Magnet;
    float MinimumDistance = 10f;
    float Scalar = 50f;
    bool IsAttached;

    bool MagnetIsActive;
    Rigidbody rb;
    Rigidbody Mrb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Magnet = GameObject.FindGameObjectWithTag("Magnet");
        rb = GetComponent<Rigidbody>();
        Mrb = Magnet.gameObject.GetComponent<Rigidbody>();
        IsAttached = false;
        MagnetIsActive = true;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (!MagnetIsActive)
        {
            transform.SetParent(null);
            rb.isKinematic = false;
            IsAttached = false;
        }
        if(!IsAttached)
        {
            if (Magnet == null || rb == null)
            {
                return;
            }

            Vector3 Direction = Magnet.transform.position - transform.position;

            float Distance = Direction.magnitude;

            if (Distance < 0.1f)
            {
                transform.SetParent(Magnet.transform);
                IsAttached = true;
                return;
            }

            if (Distance > MinimumDistance)
            {
                return;
            }
            Debug.Log((Direction.normalized * Scalar * (1 / Mathf.Pow(Distance, 3))).magnitude);
            rb.AddForce(Direction.normalized * Scalar * (1 / Mathf.Pow(Distance, 3)));
            Mrb.AddForce(-Direction.normalized * Scalar * (1 / Mathf.Pow(Distance, 3)));
        } else
        {
            if (Keyboard.current.rKey.isPressed)
            {
                if (MagnetIsActive)
                {
                    MagnetIsActive = false;
                } else
                {
                    MagnetIsActive = true;
                }
            }
        }
        
    }
}


