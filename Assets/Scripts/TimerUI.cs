using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TimerUI : MonoBehaviour
{
    public GameTimer timer;
    public TMP_Text tmpText;

    void Awake()
    {
        if (!timer) timer = FindObjectOfType<GameTimer>();
    }

    void OnEnable()
    {
        if (timer != null) timer.OnTimeChanged += UpdateReadout;
        if (timer != null) UpdateReadout(timer.TimeRemaining);
    }

    void OnDisable()
    {
        if (timer != null) timer.OnTimeChanged -= UpdateReadout;
    }

    void UpdateReadout(float seconds)
    {
        int s = Mathf.Max(0, Mathf.RoundToInt(seconds));
        int m = s / 60;
        int r = s % 60;
        string text = $"{m:00}:{r:00}";

        if (tmpText) tmpText.text = text;
    }
}
