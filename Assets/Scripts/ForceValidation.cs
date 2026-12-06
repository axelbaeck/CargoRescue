using UnityEngine;
using UnityEngine.InputSystem;

public class ForceValidation : MonoBehaviour
{
    public SpringControl TopSpring;
    float TheoreticalForce;
    float MeasuredForce;
    float TotalLoadMass;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        TotalLoadMass = 0f;
        if (Keyboard.current.nKey.wasPressedThisFrame)
        {
            foreach (GameObject Box in BoxMagnetizer.AttachedBoxes)
            {
                TotalLoadMass += Box.GetComponent<Rigidbody>().mass;
            }
            TheoreticalForce = (1 * 5 + TotalLoadMass) * -Physics.gravity.y;

            MeasuredForce = TopSpring.TotalForce;

            Debug.Log($"Theoretical force: {TheoreticalForce}");
            Debug.Log($"Measured force: {MeasuredForce}");
        }
    }
}
