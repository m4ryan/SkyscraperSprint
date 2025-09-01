using System;
using UnityEngine;

public class GameTimer : MonoBehaviour
{
    [Header("Start & Rules")]
    public float startTimeSeconds = 60f;
    public float hitPenaltySeconds = 3f;
    public float cleanRewardSeconds = 5f;

    [Header("Clamp")]
    public float minTimeSeconds = 0f;
    public float maxTimeSeconds = 999f;

    [Header("State (read-only)")]
    [SerializeField] private float timeRemaining;

    public event Action<float> OnTimeChanged; 
    public event Action OnTimeOut;        

    PlayerHitResponder hitResponder;

    void Awake()
    {
        timeRemaining = Mathf.Clamp(startTimeSeconds, minTimeSeconds, maxTimeSeconds);
        hitResponder = FindObjectOfType<PlayerHitResponder>();
    }

    void OnEnable()
    {
        if (hitResponder) hitResponder.OnPlayerHit += HandlePlayerHit;

        foreach (var w in FindObjectsOfType<CleanableWindow>())
            w.OnCleanCompleted += HandleWindowCleaned;
    }

    void OnDisable()
    {
        if (hitResponder) hitResponder.OnPlayerHit -= HandlePlayerHit;

        foreach (var w in FindObjectsOfType<CleanableWindow>())
            w.OnCleanCompleted -= HandleWindowCleaned;
    }

    void Update()
    {
        if (timeRemaining <= 0f) return;

        timeRemaining = Mathf.Max(minTimeSeconds, timeRemaining - Time.deltaTime);
        OnTimeChanged?.Invoke(timeRemaining);

        if (timeRemaining <= 0f)
            OnTimeOut?.Invoke();               
    }

    public void AddSeconds(float s)
    {
        float before = timeRemaining;
        timeRemaining = Mathf.Clamp(timeRemaining + s, minTimeSeconds, maxTimeSeconds);

        if (Mathf.Abs(timeRemaining - before) > Mathf.Epsilon)
            OnTimeChanged?.Invoke(timeRemaining); 
    }

    public void SubtractSeconds(float s) => AddSeconds(-Mathf.Abs(s));

    public float TimeRemaining => timeRemaining;

    void HandlePlayerHit() => SubtractSeconds(hitPenaltySeconds);

    void HandleWindowCleaned(CleanableWindow w)
    {
        if (!w.IsClean) return;
        AddSeconds(cleanRewardSeconds);
    }

    public void RegisterWindow(CleanableWindow w)
    {
        w.OnCleanCompleted -= HandleWindowCleaned;
        w.OnCleanCompleted += HandleWindowCleaned;
    }
}
