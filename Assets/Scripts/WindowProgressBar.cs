using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WindowProgressBar : MonoBehaviour
{
    public CleanableWindow window;   
    public Transform fill;        

    [Header("Behavior")]
    public bool hideOnComplete = true; 

    [Header("Appearance")]
    [Range(0f, 0.2f)] public float minFraction = 0f;

    // cached
    SpriteRenderer fillSR;
    Renderer[] allRenderers;      // Back + Fill renderers to toggle
    float baseScaleX = 1f;
    float halfWidthLocal;
    Vector3 baseLocalPos;

    bool hasShownOnce = false;

    void Reset()
    {
        if (!window) window = GetComponentInParent<CleanableWindow>();
        if (!fill && transform.childCount > 0)
        {
            var f = transform.Find("Fill") ?? transform.GetComponentInChildren<Transform>();
            if (f != null && f != transform) fill = f;
        }
    }

    void Awake()
    {
        if (!window) window = GetComponentInParent<CleanableWindow>();
        if (!fill) Debug.LogWarning("[WindowProgressBar] Fill not assigned.", this);

        allRenderers = GetComponentsInChildren<Renderer>(includeInactive: true);

        if (fill)
        {
            fillSR = fill.GetComponent<SpriteRenderer>();
            baseLocalPos = fill.localPosition;
            baseScaleX = fill.localScale.x;

            if (fillSR && fillSR.sprite)
                halfWidthLocal = (fillSR.sprite.bounds.size.x * baseScaleX) * 0.5f;
            else
                halfWidthLocal = 0f;
        }

        SetRenderersVisible(false);
    }

    void OnEnable()
    {
        if (!window) return;
        window.OnCleanProgress  += HandleProgress;
        window.OnCleanStarted   += HandleStarted;
        window.OnCleanCompleted += HandleCompleted;

        HandleProgress(window, window.Progress01);
    }

    void OnDisable()
    {
        if (!window) return;
        window.OnCleanProgress  -= HandleProgress;
        window.OnCleanStarted   -= HandleStarted;
        window.OnCleanCompleted -= HandleCompleted;
    }

    void HandleStarted(CleanableWindow w)
    {
        if (!hasShownOnce)
        {
            hasShownOnce = true;
            SetRenderersVisible(true);   // show the bar the first time cleaning begins
        }
        // nudge progress update to avoid 0-width flash
        HandleProgress(w, w.Progress01);
    }

    void HandleCompleted(CleanableWindow w)
    {
        HandleProgress(w, 1f);
        if (hideOnComplete) SetRenderersVisible(false);
    }

    void HandleProgress(CleanableWindow w, float p01)
    {
        if (!fill) return;

        float f = Mathf.Clamp01(Mathf.Lerp(minFraction, 1f, p01));

        var s = fill.localScale;
        s.x = baseScaleX * f;
        fill.localScale = s;

        var lp = baseLocalPos;
        lp.x = baseLocalPos.x - halfWidthLocal * (1f - f); // keep LEFT edge fixed
        fill.localPosition = lp;
    }

    void SetRenderersVisible(bool visible)
    {
        if (allRenderers == null) return;
        foreach (var r in allRenderers) if (r) r.enabled = visible;
    }
}
