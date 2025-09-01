using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimationHandler : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController controller;        // assign or auto-found
    [SerializeField] private PlayerHitResponder hitResponder;    // optional
    [SerializeField] private SpriteRenderer spriteRenderer;      // assign the visible sprite (often on a child)

    [Header("Animator Parameters")]
    [SerializeField] private string speedParam   = "Speed";
    [SerializeField] private string jumpingParam = "IsJumping";
    [SerializeField] private string hitTrigger   = "Hit";
    [SerializeField] private string cleaningParam = "IsCleaning";

    [Header("Facing / Flip")]
    [SerializeField] private bool facesRightByDefault = true;
    [SerializeField] private float flipDeadzone = 0.05f;         // don’t flip when nearly still

    private Animator anim;
    private Rigidbody2D rb;

    private System.Action<bool>  groundedHandler;
    private System.Action<float> speedHandler;
    private System.Action        jumpHandler;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        rb   = GetComponent<Rigidbody2D>();

        if (!controller)     controller     = GetComponent<PlayerController>();
        if (!spriteRenderer) spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (!hitResponder)   hitResponder   = GetComponent<PlayerHitResponder>();
    }

    private void OnEnable()
    {
        if (controller)
        {
            groundedHandler = OnGroundedChanged;
            speedHandler    = OnSpeedChanged;
            jumpHandler     = OnJump;

            controller.OnGroundedChanged += groundedHandler;
            controller.OnSpeedChanged    += speedHandler;
            controller.OnJump            += jumpHandler;
        }

        if (hitResponder) hitResponder.OnPlayerHit += HandleHit;
    }

    private void OnDisable()
    {
        if (controller)
        {
            controller.OnGroundedChanged -= groundedHandler;
            controller.OnSpeedChanged    -= speedHandler;
            controller.OnJump            -= jumpHandler;
        }
        if (hitResponder) hitResponder.OnPlayerHit -= HandleHit;
    }

    private void Update()
    {
        // Flip sprite based on horizontal velocity (fallback: no flip when almost still)
        if (!spriteRenderer) return;

        float vx = rb.velocity.x;
        if (Mathf.Abs(vx) > flipDeadzone)
        {
            bool movingLeft = vx < 0f;
            // if art faces RIGHT by default, flip when moving left
            spriteRenderer.flipX = facesRightByDefault ? movingLeft : !movingLeft;
        }
    }

    // Event Handlers
    private void OnGroundedChanged(bool grounded)
    {
        if (anim && !string.IsNullOrEmpty(jumpingParam))
            anim.SetBool(jumpingParam, !grounded);   // in air => jumpingParam = true
    }

    private void OnSpeedChanged(float speedAbsX)
    {
        if (anim && !string.IsNullOrEmpty(speedParam))
            anim.SetFloat(speedParam, speedAbsX);
    }

    private void OnCleaningChanged(bool cleaning)
{
    if (anim && !string.IsNullOrEmpty(cleaningParam))
        anim.SetBool(cleaningParam, cleaning);
}

    private void OnJump()
    {
    }

    private void HandleHit()
    {
        if (anim && !string.IsNullOrEmpty(hitTrigger))
            anim.SetTrigger(hitTrigger);
    }

    public void PlayHit() => HandleHit();

}