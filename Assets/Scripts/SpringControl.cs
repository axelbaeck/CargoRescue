using UnityEngine;

public class SpringControl : MonoBehaviour
{
    Rigidbody rb;
    Rigidbody upperRb;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public static float RestLength = 1f;
    public static float K = 1000f;
    public static float Damping = 5f;
    public float TotalForce;
    public static int BreakForce = 2000;
    public static bool IsBroken;
    public bool LinkBroken;
    public GameObject UpperV;

    //Validation

    public float MeasuredLength;
    public float MeasuredStretch;
    public float MeasuredForce;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        upperRb = UpperV.GetComponent<Rigidbody>();
        
        rb.linearDamping = 1f;
        IsBroken = false;
        LinkBroken = false;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (LinkBroken) return;

        Vector3 Direction = UpperV.gameObject.transform.position - transform.position;

        float Distance = Direction.magnitude;

        MeasuredLength = Distance;
        MeasuredStretch = Distance - RestLength;
        MeasuredForce = Mathf.Max(0f, MeasuredStretch * K);

        if (Distance < 0.0001f) return;

        float DeltaY = Distance - RestLength;

        if (DeltaY <= 0f) return;

        Vector3 Normal = Direction / Distance;

        float SpringForce = DeltaY * K;

        Vector3 UpperVelocity = upperRb != null
            ? upperRb.linearVelocity
            : Vector3.zero;

        float RelativeVelocity = Vector3.Dot(
            UpperVelocity - rb.linearVelocity,
            Normal
        );

        float DampingForce = RelativeVelocity * Damping;

        TotalForce = Mathf.Max(0f, SpringForce + DampingForce);
        
        if (TotalForce > BreakForce)
        {
            IsBroken = true;
            LinkBroken = true;
            GetComponent<LineRenderer>().enabled = false;
        
            return;
        }

        rb.AddForce(Normal * TotalForce);

        if (upperRb != null)
        {
            upperRb.AddForce(-Normal * TotalForce);
        }
    }
}
