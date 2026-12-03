using System.Runtime.InteropServices;
using UnityEngine;

public class FollowWater : MonoBehaviour
{
    public Transform water;
    public float offset = 0f;
  
    void FixedUpdate()
    {
        Vector3 p = transform.position;
        p.y = water.position.y + offset;
        transform.position = p;
    }
}
