using UnityEngine;
using UnityEngine.SceneManagement;

public class TargetArea : MonoBehaviour
{
    public static float TimeElapsed;
    float ContinuousTime;
    public static bool GameOver;
    public static int Collected;
    public static int BoxCounter;
    public Transform Boxes;
  
    void Start()
    {
        TimeElapsed = 0;
        ContinuousTime = 0;
        GameOver = false;

        Collected = 0;
    }
    void Update()
    {
        if (!GameOver)
        {
            TimeElapsed += Time.deltaTime;
            
        }

        if (BoxCounter > 0 && Collected >= BoxCounter)
        {
            
            GameOver = true;
            if (ContinuousTime - TimeElapsed > 5)
            {
                SceneManager.LoadScene("MissionCompleted");
            }
            
        }

        if (SpringControl.IsBroken)
        {
            GameOver = true;
            if (ContinuousTime - TimeElapsed > 5)
            {
                SceneManager.LoadScene("Game Over");
            }
            
        }
        ContinuousTime += Time.deltaTime;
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
