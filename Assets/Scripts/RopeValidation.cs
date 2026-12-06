
using UnityEngine;
using UnityEngine.InputSystem;

public class RopeValidation : MonoBehaviour
{
    public GameObject Rope;
    float[] MeasuredVerticeDistances;
    public float Mass = 1f;
    public float Gravity;
    float[] CalculatedVerticeDistances;
    float LastChildY;
    bool HasBeenValidated = false;

    void Start()
    {
        Gravity = Mathf.Abs(Physics.gravity.y);

        int LinkCount = Rope.transform.childCount - 1;

        MeasuredVerticeDistances = new float[LinkCount];
        CalculatedVerticeDistances = new float[LinkCount];

        for (int i = 0; i < LinkCount; i++)
        {
            int SupportedVertices = LinkCount - i;

            float Stretch = SupportedVertices * Mass * Gravity
                            / SpringControl.K;

            CalculatedVerticeDistances[i] =
                SpringControl.RestLength + Stretch;
        }
    }

    void Update()
    {
        if (HasBeenValidated) return;

        if (!Keyboard.current.vKey.wasPressedThisFrame) return;

        int count = 0;
        bool FirstChild = true;

        foreach (Transform Child in Rope.transform)
        {
            Debug.Log(Child.name);

            if (!FirstChild)
            {
                MeasuredVerticeDistances[count] =
                    Mathf.Abs(LastChildY - Child.position.y);

                count++;
            }

            LastChildY = Child.position.y;
            FirstChild = false;
        }

        HasBeenValidated = true;

        Debug.Log("Theoretical distances: " + string.Join(", ", CalculatedVerticeDistances));
        Debug.Log("Measured distances" + string.Join(", ", MeasuredVerticeDistances));
    }
}
