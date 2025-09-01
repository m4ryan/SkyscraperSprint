using UnityEngine;
using TMPro;   // Make sure you’re using TextMeshPro

public class HUDController : MonoBehaviour
{
    [Header("UI References")]
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI timerText;

    void OnEnable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged += UpdateScore;

        var timer = FindObjectOfType<GameTimer>();
        if (timer != null)
            timer.OnTimeChanged += UpdateTimer;
    }

    void OnDisable()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.OnScoreChanged -= UpdateScore;

        var timer = FindObjectOfType<GameTimer>();
        if (timer != null)
            timer.OnTimeChanged -= UpdateTimer;
    }

    void Start()
    {
        // Initialise with current values
        if (ScoreManager.Instance != null)
            UpdateScore(ScoreManager.Instance.CurrentScore);

        var timer = FindObjectOfType<GameTimer>();
        if (timer != null)
            UpdateTimer(timer.TimeRemaining);
    }

    void UpdateScore(int newScore)
    {
        scoreText.text = "Score: " + newScore.ToString();
    }

    void UpdateTimer(float newTime)
    {
        timerText.text = "Time: " + Mathf.CeilToInt(newTime).ToString();
    }
}
