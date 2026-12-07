
using UnityEngine;

[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerAnimation : MonoBehaviour
{
    [Header("Take Animation")]
    public float takeDuration = 0.35f;

    private Animator animator;
    private PlayerMovement movement;
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private string currentState = "";
    private float takeEndTime;
    private bool taking;

    private const string IDLE = "Idle";
    private const string WALK = "Walk";
    private const string RUN = "Run";
    private const string JUMP = "Jump";
    private const string CLIMB = "Climb";
    private const string TAKE = "Take";

    void Awake()
    {
        animator = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();

        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        UpdateDirection();

        // Biarkan animasi Take selesai dahulu.
        if (taking)
        {
            if (Time.time >= takeEndTime)
                taking = false;
            else
                return;
        }

        // Prioritas 1: Climbing
        if (movement.IsClimbing)
        {
            ChangeState(CLIMB);
            return;
        }

        // Prioritas 2: Jump / Falling
        if (!movement.IsGrounded)
        {
            ChangeState(JUMP);
            return;
        }

        float horizontalSpeed =
            Mathf.Abs(movement.HorizontalInput);

        // Prioritas 3: Idle
        if (horizontalSpeed < 0.01f)
        {
            ChangeState(IDLE);
            return;
        }

        // Prioritas 4: Run atau Walk
        if (movement.IsRunning)
            ChangeState(RUN);
        else
            ChangeState(WALK);
    }

    void UpdateDirection()
    {
        if (spriteRenderer == null)
            return;

        if (movement.HorizontalInput > 0.01f)
        {
            spriteRenderer.flipX = false;
        }
        else if (movement.HorizontalInput < -0.01f)
        {
            spriteRenderer.flipX = true;
        }
    }

    void ChangeState(string newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;
        animator.Play(newState, 0, 0f);
    }

    public void PlayTake()
    {
        taking = true;
        takeEndTime = Time.time + takeDuration;

        currentState = TAKE;
        animator.Play(TAKE, 0, 0f);
    }
}
