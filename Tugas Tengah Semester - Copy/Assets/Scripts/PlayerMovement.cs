using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    public float runSpeed = 12f;
    public float jumpForce = 12f;

    [Header("Ground Check")]
    public Transform groundCheck;
    public float groundCheckRadius = 0.15f;
    public LayerMask groundLayer;

    [Header("Climbing")]
    public float climbSpeed = 4f;
    public float ropeSnapSpeed = 12f;
    public float climbHoldDelay = 0.25f;

    private Rigidbody2D rb;
    private PlayerAudio playerAudio;
    private float normalGravity;

    private float horizontal;
    private float vertical;
    private float upHoldTimer;

    private bool grounded;
    private bool jumpRequested;
    private bool climbing;
    private bool mustReleaseClimb;

    private Rope currentRope;

    // Dibaca oleh PlayerAnimation.cs dan PlayerAudio.cs
    public bool IsRunning { get; private set; }
    public bool IsClimbing => climbing;
    public bool IsGrounded => grounded;
    public float HorizontalInput => horizontal;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        playerAudio = GetComponent<PlayerAudio>();
        normalGravity = rb.gravityScale;
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
        {
            horizontal = 0f;
            vertical = 0f;
            jumpRequested = false;
            IsRunning = false;
            return;
        }

        // Horizontal input
        horizontal = 0f;

        if (Input.GetKey(KeyCode.A) ||
            Input.GetKey(KeyCode.LeftArrow))
        {
            horizontal = -1f;
        }

        if (Input.GetKey(KeyCode.D) ||
            Input.GetKey(KeyCode.RightArrow))
        {
            horizontal = 1f;
        }

        // Sprint
        bool shiftHeld =
            Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift);

        IsRunning = shiftHeld &&
                    Mathf.Abs(horizontal) > 0.01f &&
                    !climbing;

        // Jump / Climb input
        bool upHeld =
            Input.GetKey(KeyCode.W) ||
            Input.GetKey(KeyCode.Space);

        bool upPressed =
            Input.GetKeyDown(KeyCode.W) ||
            Input.GetKeyDown(KeyCode.Space);

        bool downHeld =
            Input.GetKey(KeyCode.S) ||
            Input.GetKey(KeyCode.DownArrow);

        if (upHeld)
            upHoldTimer += Time.deltaTime;
        else
            upHoldTimer = 0f;

        if (!upHeld && !downHeld)
            mustReleaseClimb = false;

        // Ground check
        grounded = groundCheck != null &&
            Physics2D.OverlapCircle(
                groundCheck.position,
                groundCheckRadius,
                groundLayer
            );

        if (climbing)
        {
            // A/D melepas tali.
            if (Mathf.Abs(horizontal) > 0.01f)
            {
                StopClimbing(true);
                return;
            }

            if (currentRope == null)
            {
                StopClimbing(true);
                return;
            }

            vertical = upHeld ? 1f :
                       downHeld ? -1f : 0f;

            return;
        }

        // Lompat ketika menyentuh tanah.
        if (upPressed && grounded)
        {
            jumpRequested = true;
        }

        // Mulai memanjat.
        if (currentRope != null &&
            !mustReleaseClimb &&
            Mathf.Abs(horizontal) < 0.01f)
        {
            bool wantsToClimb =
                (upHeld &&
                 upHoldTimer >= climbHoldDelay) ||
                downHeld;

            if (wantsToClimb)
            {
                StartClimbing();
            }
        }
    }

    void FixedUpdate()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
        {
            rb.velocity = Vector2.zero;
            return;
        }

        if (climbing && currentRope != null)
        {
            rb.gravityScale = 0f;

            float targetX = Mathf.MoveTowards(
                rb.position.x,
                currentRope.transform.position.x,
                ropeSnapSpeed * Time.fixedDeltaTime
            );

            float targetY = Mathf.Clamp(
                rb.position.y +
                vertical * climbSpeed *
                Time.fixedDeltaTime,
                currentRope.BottomY,
                currentRope.TopY
            );

            rb.velocity = new Vector2(
                (targetX - rb.position.x) /
                    Time.fixedDeltaTime,
                (targetY - rb.position.y) /
                    Time.fixedDeltaTime
            );
        }
        else
        {
            rb.gravityScale = normalGravity;

            float currentSpeed =
                IsRunning ? runSpeed : moveSpeed;

            rb.velocity = new Vector2(
                horizontal * currentSpeed,
                rb.velocity.y
            );

            if (jumpRequested)
            {
                rb.velocity = new Vector2(
                    rb.velocity.x,
                    jumpForce
                );

                // Play jump sound
                if (playerAudio != null)
                    playerAudio.PlayJumpSFX();
            }
        }

        jumpRequested = false;
    }

    void StartClimbing()
    {
        climbing = true;
        jumpRequested = false;
        vertical = 0f;

        rb.gravityScale = 0f;
        rb.velocity = Vector2.zero;
        IsRunning = false;
    }

    void StopClimbing(bool requireRelease)
    {
        climbing = false;
        vertical = 0f;
        rb.gravityScale = normalGravity;

        if (requireRelease)
            mustReleaseClimb = true;
    }

    public void EnterRope(Rope rope)
    {
        currentRope = rope;
    }

    public void ExitRope(Rope rope)
    {
        if (currentRope == rope)
        {
            currentRope = null;

            if (climbing)
                StopClimbing(true);
        }
    }

    void OnDrawGizmosSelected()
    {
        if (groundCheck == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(
            groundCheck.position,
            groundCheckRadius
        );
    }
}