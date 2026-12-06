using System;
using UnityEngine;
using UnityEngine.Rendering;


public class Waves : MonoBehaviour
{

    public float amplitude = 1f;
    public float frequency = .35f;
    public float wavelenght = 30f;
    const float pi= (float) Math.PI;



    // For Validation
    public int trackedVertex = 525;
    private float aMax;
    private float aMin;
    bool hasPrev = false;
    float prevY ;
    float lastCross = float.NaN;
    float tcross = float.NaN;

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
            v[i].y = amplitude * Mathf.Sin(((2*pi)/wavelenght)*original[i].z-(2*pi*frequency*Time.time));
            
        }
        mesh.vertices = v;
        mesh.RecalculateNormals();
        validation(v);
    }

    void validation(Vector3[] v)
{
    float y = v[trackedVertex].y;
    aMin = Mathf.Min(aMin, y);
    aMax = Mathf.Max(aMax, y);

    if (hasPrev && prevY < 0f && y >= 0f)
    {
        float tcross = Time.time;

        if (!float.IsNaN(lastCross))
        {
            float period = tcross - lastCross;
            Debug.Log($"Amplitude: min = {aMin:F3}, max = {aMax:F3} (expected ±{amplitude:F3})\n" +
                      $"Period: {period:F3} s, expected {1f / frequency:F3} s");

            aMin = float.MaxValue;
            aMax = float.MinValue;
        }

        lastCross = tcross;
    }

    prevY = y;
    hasPrev = true;
}
}
