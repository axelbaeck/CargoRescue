using UnityEngine;

public class TargetArea : MonoBehaviour
{

    public static int Collected;
    public static int BoxCounter;
    public Transform Boxes;
  
    void Start()
    {
        Collected = 0;
        BoxCounter = Boxes.childCount;
    }
    void Update()
    {
       if (Collected >= BoxCounter)
        {
            Debug.Log("You Won");
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Boxes")
        {
            Collected++;
            Debug.Log(Collected);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.gameObject.tag == "Boxes")
        {
            Collected--;
            Debug.Log(Collected);
        }
    }
}
