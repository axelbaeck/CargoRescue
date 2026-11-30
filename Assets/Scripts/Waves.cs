using System;
using UnityEngine;


public class Waves : MonoBehaviour
{

    public float amplitude = 1f;
    public float frequency = .35f;
    public float wavelenght = 30f;
    const float pi= (float) Math.PI;
    private float aMax;
    private float aMin;
    private float frequencyval;
    private float waveval;
    public int trackedVertex = 525;

    Mesh mesh;
    Vector3[] original;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       mesh = GetComponent<MeshFilter>().mesh;
       original = mesh.vertices;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
    
        Vector3[] v = mesh.vertices;

        for (int i = 0; i < v.Length; i++)
        {
            v[i].y = amplitude * Mathf.Sin(((2*pi)/wavelenght)*original[i].x-(2*pi*frequency*Time.time));
            
        }
        mesh.vertices = v;
        mesh.RecalculateNormals();
    }

    void validation(Vector3[] v)
    {
        float y = v[trackedVertex].y;
        aMin = MathF.Min(aMin, y);
        aMax = MathF.Max(aMax, y);

        

    }
}
