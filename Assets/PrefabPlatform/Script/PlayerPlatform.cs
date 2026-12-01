
using UnityEngine;

public class PlayerPlatform : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 8f;
    public float groundAcceleration = 20f;
    public float airAcceleration = 10f;
    public float groundDeceleration = 25f;
    public float airDeceleration = 15f;

    private bool flip = false;

    [Header("Jump Settings")]
    public float jumpForce = 16f;
    public float jumpCutMultiplier = 0.5f;
    public float fallMultiplier = 2.5f;
    public float lowJumpMultiplier = 2f;

    [Header("Jump Reliability")]
    public float jumpBufferTime = 0.15f;
    public float coyoteTime = 0.15f;

    private float jumpBufferCounter;
    private float coyoteTimeCounter;

    [Header("Ground Detection")]
    public Transform groundCheck;
    public Vector2 groundCheckSize = new Vector2(0.8f, 0.1f);
    public float groundCheckDistance = 0.15f;
    public LayerMask groundLayer;

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    private Rigidbody2D rb;

    private bool isGrounded;
    private bool isFacingRight = true;
    private bool isJumping;
    private bool movementDisabled = false;

    private float horizontalInput;

    // Animation parameters
    private static readonly int IsRunning =
        Animator.StringToHash("isRunning");

    private static readonly int IsGrounded =
        Animator.StringToHash("isGrounded");

    private static readonly int VerticalVelocity =
        Animator.StringToHash("verticalVelocity");


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (spriteRenderer == null)
            spriteRenderer = GetComponent<SpriteRenderer>();

        if (animator == null)
            animator = GetComponent<Animator>();
    }


    void Update()
    {
        if (movementDisabled)
        {
            horizontalInput = 0f;
            UpdateAnimations();
            return;
        }

        // Only allow forward movement
        horizontalInput = Mathf.Clamp01(
            Input.GetAxisRaw("Horizontal")
        );

        // Jump buffering
        if (Input.GetButtonDown("Jump"))
        {
            jumpBufferCounter = jumpBufferTime;
        }
        else
        {
            jumpBufferCounter -= Time.deltaTime;
        }

        // Shorten jump when button is released
        if (Input.GetButtonUp("Jump") && rb.linearVelocity.y > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                rb.linearVelocity.y * jumpCutMultiplier
            );
        }

        UpdateAnimations();
    }


    void FixedUpdate()
    {
        // Completely disable movement after death
        if (movementDisabled)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            return;
        }

        CheckGrounded();

        // Coyote time
        if (isGrounded)
        {
            coyoteTimeCounter = coyoteTime;
        }
        else
        {
            coyoteTimeCounter -= Time.fixedDeltaTime;
        }

        Move();

        HandleJump();

        ApplyBetterGravity();
    }


    void Move()
    {
        float targetSpeed = horizontalInput * moveSpeed;

        float speedDiff = targetSpeed - rb.linearVelocity.x;

        float accelerationRate =
            Mathf.Abs(targetSpeed) > 0.01f
            ? (isGrounded ? groundAcceleration : airAcceleration)
            : (isGrounded ? groundDeceleration : airDeceleration);

        float movement = speedDiff * accelerationRate;

        rb.AddForce(Vector2.right * movement);
    }


    void HandleJump()
    {
        if (jumpBufferCounter > 0 && coyoteTimeCounter > 0)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                jumpForce
            );

            jumpBufferCounter = 0f;
            coyoteTimeCounter = 0f;

            isGrounded = false;
            isJumping = true;
        }
    }


    void ApplyBetterGravity()
    {
        if (rb.linearVelocity.y < 0)
        {
            rb.linearVelocity += Vector2.up *
                Physics2D.gravity.y *
                (fallMultiplier - 1) *
                Time.fixedDeltaTime;
        }
        else if (rb.linearVelocity.y > 0 && !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector2.up *
                Physics2D.gravity.y *
                (lowJumpMultiplier - 1) *
                Time.fixedDeltaTime;
        }
    }


    void CheckGrounded()
    {
        if (groundCheck == null)
            return;

        RaycastHit2D hit = Physics2D.BoxCast(
            groundCheck.position,
            groundCheckSize,
            0f,
            Vector2.down,
            groundCheckDistance,
            groundLayer
        );

        isGrounded = hit.collider != null;
    }


    // Stop all player movement
    public void StopMovement()
    {
        movementDisabled = true;

        moveSpeed = 0f;
        jumpForce = 0f;

        horizontalInput = 0f;
        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        setFlip(false);
    }


    void Flip()
    {
        isFacingRight = !isFacingRight;

        if (flip)
        {
            Vector3 theScale = transform.localScale;
            theScale.x *= -1;
            transform.localScale = theScale;
        }
    }


    public void setFlip(bool flip1)
    {
        this.flip = flip1;
    }


    void UpdateAnimations()
    {
        if (animator != null)
        {
            animator.SetBool(
                IsRunning,
                !movementDisabled && Mathf.Abs(horizontalInput) > 0.1f
            );

            animator.SetBool(IsGrounded, isGrounded);

            animator.SetFloat(
                VerticalVelocity,
                rb.linearVelocity.y
            );
        }
    }


    void OnDrawGizmosSelected()
    {
        if (groundCheck != null)
        {
            Gizmos.color = isGrounded ? Color.green : Color.red;

            Gizmos.DrawWireCube(
                groundCheck.position + Vector3.down * groundCheckDistance,
                groundCheckSize
            );
        }
    }
}
