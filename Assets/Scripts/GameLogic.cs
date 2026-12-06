using UnityEngine;
using TMPro;

public class GameLogic : MonoBehaviour
{
    public TMP_Text LoadText;
    public TMP_Text MagnetText;
    public TMP_Text ScoreText;
    public TMP_Text TimeText;
    public SpringControl UpperSpring;
    float Load = 0;
    int MaxLoad;
    int Boxes;
    int Collected;
    float Seconds;
    int Minutes;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        MaxLoad = SpringControl.BreakForce;
        Boxes = TargetArea.BoxCounter;
    }

    // Update is called once per frame
    void Update()
    {
        Load = UpperSpring.TotalForce;

        LoadText.text = $"Max Load:\n{MaxLoad}N\n\nCurrent Load:\n{Load:F1}N";

        MagnetText.text = MagnetControl.IsActive
            ? "Magnet: ON"
            : "Magnet: OFF";

        Collected = TargetArea.Collected;

        ScoreText.text = $"Boxes Delivered:\n{Collected}/{Boxes}";

        Seconds = TargetArea.TimeElapsed;

        Minutes = Mathf.FloorToInt(Seconds / 60);
        Seconds = Mathf.FloorToInt(Seconds % 60);
        TimeText.text = $"Time: {Minutes:00}:{Seconds:00}";
    }
}
