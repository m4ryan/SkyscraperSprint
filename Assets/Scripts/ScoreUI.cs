using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreUI : MonoBehaviour
{

    public ScoreManager scoreManager;

    [Header("Assign one of these")]
    public TMP_Text tmpText;

    [Header("Format")]
    public string prefix = "Score: ";


    void Awake()
    {
        if (!scoreManager) scoreManager = FindObjectOfType<ScoreManager>();
    }

    void OnEnable()
    {
        if (scoreManager)
        {
            scoreManager.OnScoreChanged += UpdateText;
            UpdateText(scoreManager.CurrentScore);
        }
    }

    void OnDisable()
    {
        if (scoreManager)
            scoreManager.OnScoreChanged -= UpdateText;
    }

    void UpdateText(int value)
    {
        string s = prefix + value.ToString();
        if (tmpText)   tmpText.text = s;
    }
}
