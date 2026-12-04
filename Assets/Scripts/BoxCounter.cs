using UnityEngine;

public class TargetArea : MonoBehaviour
{
    public static float TimeElapsed;
    public static bool GameWon;
    public static int Collected;
    public static int BoxCounter;
    public Transform Boxes;
  
    void Start()
    {
        TimeElapsed = 0;
        GameWon = false;

        Collected = 0;
        BoxCounter = Boxes.childCount;
    }
    void Update()
    {
        if (!GameWon)
        {
            TimeElapsed += Time.deltaTime;
        
            if (BoxCounter > 0 && Collected >= BoxCounter)
            {
                
                GameWon = true;
                Debug.Log($"You won the game in {TimeElapsed:F1} seconds.");
            }
        }

    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Boxes") && !other.isTrigger)
        {
            Collected++;
            Debug.Log(Collected);
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Boxes") && !other.isTrigger)
        {
            Collected--;
            Debug.Log(Collected);
        }
    }
}
