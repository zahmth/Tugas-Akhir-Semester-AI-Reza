
using UnityEngine;

/// <summary>
/// Pixel-art dust trail effects: running, jump, landing, stop.
/// Reads state only from PlayerMovement - does NOT modify it.
/// </summary>
[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerDustEffect : MonoBehaviour
{
    [Header("Particle Systems")]
    public ParticleSystem dustRunning;
    public ParticleSystem dustJump;
    public ParticleSystem dustLand;
    public ParticleSystem dustStop;

    [Header("Thresholds")]
    [Tooltip("Minimum horizontal speed (units/s) to emit running dust")]
    public float runDustMinSpeed = 0.5f;

    [Tooltip("Minimum horizontal speed (units/s) before stopping to trigger stop dust")]
    public float stopDustMinSpeed = 1.5f;

    private PlayerMovement movement;
    private Rigidbody2D rb;

    private bool wasGrounded;
    private bool wasClimbing;
    private float prevHorizInput;
    private float prevHorizSpeed;

    private int initFramesLeft = 5;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();
        rb = GetComponent<Rigidbody2D>();

        HardStop(dustRunning);
        HardStop(dustJump);
        HardStop(dustLand);
        HardStop(dustStop);
    }

    void Start()
    {
        wasGrounded = movement.IsGrounded;
        wasClimbing = movement.IsClimbing;
        prevHorizInput = movement.HorizontalInput;
        prevHorizSpeed = Mathf.Abs(rb.velocity.x);
    }

    void OnDisable()
    {
        HardStop(dustRunning);
    }

    void Update()
    {
        // Ignore transitions during the first few frames.
        if (initFramesLeft > 0)
        {
            initFramesLeft--;

            wasGrounded = movement.IsGrounded;
            wasClimbing = movement.IsClimbing;
            prevHorizInput = movement.HorizontalInput;
            prevHorizSpeed = Mathf.Abs(rb.velocity.x);

            return;
        }

        // Stop running dust during game over.
        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
        {
            HardStop(dustRunning);
            return;
        }

        bool grounded = movement.IsGrounded;
        bool climbing = movement.IsClimbing;

        float horizIn = movement.HorizontalInput;
        float horizSpd = Mathf.Abs(rb.velocity.x);

        // LANDING
        if (grounded &&
            !wasGrounded &&
            !wasClimbing &&
            !climbing)
        {
            Burst(dustLand);
        }

        // JUMP
        if (!grounded &&
            wasGrounded &&
            !climbing &&
            rb.velocity.y > 0.5f)
        {
            Burst(dustJump);
        }

        // STOP DUST
        bool wasMoving = Mathf.Abs(prevHorizInput) > 0.01f;
        bool nowStopped = Mathf.Abs(horizIn) < 0.01f;

        if (wasMoving &&
            nowStopped &&
            grounded &&
            !climbing &&
            prevHorizSpeed >= stopDustMinSpeed)
        {
            Burst(dustStop);
        }

        // RUNNING DUST
        bool wantRun = grounded &&
                       !climbing &&
                       horizSpd >= runDustMinSpeed;

        if (wantRun)
        {
            if (dustRunning != null && !dustRunning.isPlaying)
            {
                dustRunning.Play();
            }

        }
        else
        {
            if (dustRunning != null && dustRunning.isPlaying)
            {
                dustRunning.Stop(
                    false,
                    ParticleSystemStopBehavior.StopEmitting
                );
            }
        }

        // Save state for the next frame.
        wasGrounded = grounded;
        wasClimbing = climbing;
        prevHorizInput = horizIn;
        prevHorizSpeed = horizSpd;
    }

    // Set running dust direction opposite to character movement.
    private void SetRunDirection(float horizInput)
    {
        if (dustRunning == null)
            return;

        var vel = dustRunning.velocityOverLifetime;

        float dir = horizInput >= 0f ? -1f : 1f;

        // Keep all Linear velocity axes in Two Constants mode.
        vel.x = new ParticleSystem.MinMaxCurve(
            dir * 1.0f,
            dir * 2.5f
        );

        vel.y = new ParticleSystem.MinMaxCurve(
            0.5f,
            1.5f
        );

        vel.z = new ParticleSystem.MinMaxCurve(
            0f,
            0f
        );
    }

    private void Burst(ParticleSystem ps)
    {
        if (ps == null)
            return;

        ps.Stop(
            false,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        ps.Play();
    }

    private void HardStop(ParticleSystem ps)
    {
        if (ps == null)
            return;

        ps.Stop(
            false,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );
    }
}
