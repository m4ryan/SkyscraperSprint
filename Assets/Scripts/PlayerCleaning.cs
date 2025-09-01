using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PlayerCleaning : MonoBehaviour
{

    [Header("Input")]
    public KeyCode cleanKey = KeyCode.E;

    [Header("Animator (optional)")]
    public Animator animator;
    public string cleaningParam = "IsCleaning";

    [Header("Rules")]
    public bool requireGrounded = true;

    PlayerController controller;      // for grounded check
    CleanableWindow currentWindow;

    void Awake()
    {
        controller = GetComponent<PlayerController>();
        if (!animator) animator = GetComponent<Animator>();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        bool holding = Input.GetKey(cleanKey);
        bool groundedOK = !requireGrounded || (controller && controller.IsGrounded());
        bool canClean = holding && groundedOK && currentWindow != null && !currentWindow.IsClean;
        
        if (canClean) {
            currentWindow.AddCleaningTime(Time.deltaTime);
        }

        if (animator && !string.IsNullOrEmpty(cleaningParam))
            animator.SetBool(cleaningParam, canClean);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var w = other.GetComponent<CleanableWindow>();
        if (w != null && (currentWindow == null || currentWindow.IsClean))
            currentWindow = w;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (currentWindow != null && other.GetComponent<CleanableWindow>() == currentWindow)
        {
            currentWindow = null;
            if (animator && !string.IsNullOrEmpty(cleaningParam))
                animator.SetBool(cleaningParam, false);
        }
    }
}
