using System;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class CleanableWindow : MonoBehaviour
{
    [Header("Cleaning")]
    [Tooltip("Seconds of holding E required to finish this window.")]
    public float requiredHoldTime = 1.2f;
    [Tooltip("Lose progress per second when not cleaning (0 = no decay).")]
    public float decayPerSecond = 0f;

    [Header("State (read-only)")]
    [SerializeField] private float progress01 = 0f;
    [SerializeField] private bool isClean = false;

    public event Action<CleanableWindow> OnCleanStarted;
    public event Action<CleanableWindow, float> OnCleanProgress;
    public event Action<CleanableWindow> OnCleanCompleted;

    private BoxCollider2D col;
    private bool isBeingCleanedThisFrame;

    [Header("Scoring")]
    public int scoreValue = 10;
    private bool scoreAwarded = false; // prevent double-scoring

    void Awake()
    {
        col = GetComponent<BoxCollider2D>();
        col.isTrigger = true; // player enters this to clean
    }

    void Update()
    {
        // passive decay when not being cleaned
        if (!isClean && decayPerSecond > 0f && progress01 > 0f && !isBeingCleanedThisFrame)
        {
            progress01 = Mathf.Max(0f, progress01 - (decayPerSecond * Time.deltaTime / Mathf.Max(0.01f, requiredHoldTime)));
            OnCleanProgress?.Invoke(this, progress01);
        }
        isBeingCleanedThisFrame = false;
    }

    public void AddCleaningTime(float deltaSeconds)
    {
        if (isClean) return;

        if (progress01 <= 0f) 
            OnCleanStarted?.Invoke(this);

        progress01 += deltaSeconds / Mathf.Max(0.01f, requiredHoldTime);
        progress01 = Mathf.Clamp01(progress01);
        isBeingCleanedThisFrame = true;

        OnCleanProgress?.Invoke(this, progress01);

        // window finished cleaning
        if (progress01 >= 1f && !isClean)
        {
            Debug.Log("Window is now clean!");
            isClean = true;

            // fire completion event for UI/animations
            OnCleanCompleted?.Invoke(this);

            // add score + notify level manager
            CompleteCleaning();
        }
    }

    private void CompleteCleaning()
    {
        if (scoreAwarded) return; // make sure it only happens once
        scoreAwarded = true;

        // Notify ScoreManager
        if (ScoreManager.Instance != null)
        {
            ScoreManager.Instance.AddScore(scoreValue);
        }

        // Notify LevelManager
        if (LevelManager.Instance != null)
        {
            LevelManager.Instance.OnWindowCleaned(this);
        }
    }

    // Public getters
    public float Progress01 => progress01;
    public bool IsClean => isClean;
}
