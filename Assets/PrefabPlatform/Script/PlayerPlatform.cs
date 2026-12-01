
using UnityEngine;
using System.Collections.Generic;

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
    public float coyoteTime = 0.10f;

    private float jumpBufferCounter;
    private float coyoteTimeCounter;

    [Header("Ground Detection")]
    public string groundTag = "Ground";

    [Header("Visuals")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;

    private Rigidbody2D rb;
    private Collider2D playerCollider;

    private bool isGrounded;
    private bool movementDisabled = false;

    private float horizontalInput;

    // Keep track of multiple ground contacts
    private HashSet<Collider2D> groundContacts =
        new HashSet<Collider2D>();

    private static readonly int IsRunning =
        Animator.StringToHash("isRunning");

    private static readonly int IsGrounded =
        Animator.StringToHash("isGrounded");

    private static readonly int VerticalVelocity =
        Animator.StringToHash("verticalVelocity");


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        playerCollider = GetComponent<Collider2D>();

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

        // Forward movement only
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

        // Jump cut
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
        if (movementDisabled)
        {
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;
            return;
        }

        isGrounded = groundContacts.Count > 0 &&
                     rb.linearVelocity.y <= 0.05f;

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

        rb.AddForce(Vector2.right * speedDiff * accelerationRate);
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
            groundContacts.Clear();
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
        else if (rb.linearVelocity.y > 0 &&
                 !Input.GetButton("Jump"))
        {
            rb.linearVelocity += Vector2.up *
                Physics2D.gravity.y *
                (lowJumpMultiplier - 1) *
                Time.fixedDeltaTime;
        }
    }


    void OnCollisionEnter2D(Collision2D collision)
    {
        CheckGroundCollision(collision);
    }


    void OnCollisionStay2D(Collision2D collision)
    {
        CheckGroundCollision(collision);
    }


    void CheckGroundCollision(Collision2D collision)
    {
        if (!collision.gameObject.CompareTag(groundTag))
            return;

        foreach (ContactPoint2D contact in collision.contacts)
        {
            // Only count contact with the top of the platform
            if (contact.normal.y > 0.5f)
            {
                groundContacts.Add(collision.collider);
                break;
            }
        }
    }


    void OnCollisionExit2D(Collision2D collision)
    {
        groundContacts.Remove(collision.collider);
    }


    public void StopMovement()
    {
        movementDisabled = true;

        moveSpeed = 0f;
        jumpForce = 0f;

        horizontalInput = 0f;
        jumpBufferCounter = 0f;
        coyoteTimeCounter = 0f;

        groundContacts.Clear();
        isGrounded = false;

        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;

        setFlip(false);
    }


    public void setFlip(bool flip1)
    {
        flip = flip1;
    }


    void UpdateAnimations()
    {
        if (animator != null)
        {
            animator.SetBool(
                IsRunning,
                !movementDisabled && horizontalInput > 0.1f
            );

            animator.SetBool(IsGrounded, isGrounded);

            animator.SetFloat(
                VerticalVelocity,
                rb.linearVelocity.y
            );
        }
    }
}
