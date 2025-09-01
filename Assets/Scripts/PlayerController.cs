using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float acceleration = 60f;
    [SerializeField] private float deceleration = 80f;
    [SerializeField] private float velPower = 0.9f;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 10f;
    [Tooltip("Allow jump shortly AFTER leaving ground (seconds).")]
    [SerializeField] private float coyoteTime = 0.12f;
    [Tooltip("Queue a jump shortly BEFORE landing (seconds).")]
    [SerializeField] private float jumpBufferTime = 0.12f;
    [Tooltip("Extra gravity when falling.")]
    [SerializeField] private float fallGravityMult = 4.0f;
    [Tooltip("Extra gravity when jump is released early.")]
    [SerializeField] private float lowJumpGravityMult = 6f;

    [Header("Grounding")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundCheckRadius = 0.18f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D playerRb;
    private Collider2D playerCol;
    private SpriteRenderer spriteRenderer;

    private float inputX;
    private bool jumpPressed;
    private bool jumpReleased;

    private bool isGrounded;
    private float lastTimeOnGround;      // coyote timer
    private float lastTimeJumpPressed;   // jump buffer

    public System.Action<bool> OnGroundedChanged;
    public System.Action<float> OnSpeedChanged;
    public System.Action OnJump;

    // Start is called before the first frame update
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
        playerCol = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        // Inputs
        inputX = Input.GetAxisRaw("Horizontal");
        if (Input.GetButtonDown("Jump")) jumpPressed = true;
        if (Input.GetButtonUp("Jump")) jumpReleased = true;

        // Track Timers for coyote and jump buffer
        if (isGrounded) lastTimeOnGround = coyoteTime;
        else lastTimeOnGround -= Time.deltaTime;

        if (jumpPressed) { lastTimeJumpPressed = jumpBufferTime; jumpPressed = false; }
        else { lastTimeJumpPressed -= Time.deltaTime; }

        OnSpeedChanged?.Invoke(Mathf.Abs(playerRb.velocity.x));
    }

    void FixedUpdate()
    {
        // Ground Check
        bool wasGrounded = isGrounded;
        if (groundCheck != null) isGrounded = Physics2D.OverlapCircle(groundCheck.position, groundCheckRadius, groundLayer);
        else Debug.LogWarning("PlayerController: groundCheck not assigned.");

        if (wasGrounded != isGrounded) OnGroundedChanged?.Invoke(isGrounded);

        // Horizontal movement
        float targetSpeed = inputX * moveSpeed;
        float speedDiff = targetSpeed - playerRb.velocity.x;

        float accelRate = (Mathf.Abs(targetSpeed) > 0.01f) ? acceleration : deceleration;
        float movement = Mathf.Pow(Mathf.Abs(speedDiff) * accelRate, velPower) * Mathf.Sign(speedDiff);

        playerRb.AddForce(movement * Vector2.right, ForceMode2D.Force);

        // Jump
        if (lastTimeOnGround > 0f && lastTimeJumpPressed > 0f)
        {
            DoJump();
            lastTimeOnGround = 0f;
            lastTimeJumpPressed = 0f;
        }

        if (playerRb.velocity.y < 0f)
        {
            // falling
            playerRb.velocity += Vector2.up * Physics2D.gravity.y * (fallGravityMult - 1f) * Time.fixedDeltaTime;
        }
        else if (playerRb.velocity.y > 0f && jumpReleased)
        {
            // jump cut (released early)
            playerRb.velocity += Vector2.up * Physics2D.gravity.y * (lowJumpGravityMult - 1f) * Time.fixedDeltaTime;
        }

        jumpReleased = false;

    }

    private void DoJump()
    {
        // set Y velocity first for consistent jumps (works well with coyote)
        Vector2 v = playerRb.velocity;
        v.y = jumpForce;
        playerRb.velocity = v;
        OnJump?.Invoke();
    }
    
    // Gizmos for ground check
    private void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(groundCheck.position, groundCheckRadius);
    }

    public float HorizontalSpeed() => playerRb ? playerRb.velocity.x : 0f;
    public bool IsGrounded() => isGrounded;
}
