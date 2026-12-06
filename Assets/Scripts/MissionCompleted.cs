using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MissionCompleted : MonoBehaviour
{
    public TMP_Text TimeResultText;
    public TMP_Text ResultText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int Minutes = Mathf.FloorToInt(TargetArea.TimeElapsed / 60);
        int Seconds = Mathf.FloorToInt(TargetArea.TimeElapsed % 60);

        TimeResultText.text = $"{Minutes:00}:{Seconds:00}";
        ResultText.text = $"{TargetArea.Collected}/{TargetArea.BoxCounter}";
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestartGame()
    {
        SceneManager.LoadScene("CargoRescue");
    }

    public void ExitGame()
    {
        Application.Quit();
    }
}
