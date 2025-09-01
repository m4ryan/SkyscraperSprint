using UnityEngine;
using TMPro;
using System;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager Instance { get; private set; }

    [Header("Scoring")]
    public int pointsPerWindow = 10;

    [Header("State (read-only)")]
    [SerializeField] private int score;

    [Header("UI Reference")]
    public TextMeshProUGUI scoreText;

    public event Action<int> OnScoreChanged;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void Start()
    {
        UpdateScoreUI();
    }

    void OnEnable()
    {
        foreach (var w in FindObjectsOfType<CleanableWindow>())
        {
            RegisterWindow(w);
        }
    }

    void OnDisable()
    {
        foreach (var w in FindObjectsOfType<CleanableWindow>())
        {
            if (w != null)
                w.OnCleanCompleted -= HandleWindowCleaned;
        }
    }

    private void HandleWindowCleaned(CleanableWindow w)
    {
        AddScore(pointsPerWindow);
    }

    public int CurrentScore => score;

    public void RegisterWindow(CleanableWindow w)
    {
        if (!w) return;
        w.OnCleanCompleted -= HandleWindowCleaned;
        w.OnCleanCompleted += HandleWindowCleaned;
    }

    public void ResetScore()
    {
        score = 0;
        NotifyScoreChanged();
    }

    public void AddCustomScore(int amount)
    {
        score += amount;
        NotifyScoreChanged();
    }

    public void AddScore(int amount) => AddCustomScore(amount);

    private void NotifyScoreChanged()
    {
        UpdateScoreUI();
        OnScoreChanged?.Invoke(score); 
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
            scoreText.text = "Score: " + score.ToString();
    }
}
