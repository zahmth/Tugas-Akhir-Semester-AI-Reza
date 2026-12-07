using UnityEngine;

[RequireComponent(typeof(PlayerMovement))]
[RequireComponent(typeof(AudioSource))]
public class PlayerAudio : MonoBehaviour
{
    [Header("Audio Source")]
    public AudioSource audioSource;

    [Header("Audio Clips")]
    public AudioClip walkSFX;
    public AudioClip runSFX;
    public AudioClip climbSFX;
    public AudioClip jumpSFX;
    public AudioClip takeSFX;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float loopVolume = 0.7f;

    [Range(0f, 1f)]
    public float sfxVolume = 1f;

    private PlayerMovement movement;
    private AudioClip currentLoopClip;

    void Awake()
    {
        movement = GetComponent<PlayerMovement>();

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    void Update()
    {
        if (GameManager.Instance != null &&
            GameManager.Instance.IsGameOver)
        {
            StopLoop();
            return;
        }

        AudioClip wantedClip = null;

        if (movement.IsClimbing)
        {
            wantedClip = climbSFX;
        }
        else if (movement.IsGrounded &&
                 Mathf.Abs(movement.HorizontalInput) > 0.01f)
        {
            wantedClip = movement.IsRunning ? runSFX : walkSFX;
        }

        SetLoop(wantedClip);
    }

    void SetLoop(AudioClip clip)
    {
        if (audioSource == null)
            return;

        if (clip == currentLoopClip && audioSource.isPlaying)
            return;

        if (clip == null)
        {
            StopLoop();
            return;
        }

        currentLoopClip = clip;
        audioSource.clip = clip;
        audioSource.loop = true;
        audioSource.volume = loopVolume;
        audioSource.Play();
    }

    void StopLoop()
    {
        if (audioSource != null && audioSource.isPlaying)
            audioSource.Stop();

        currentLoopClip = null;
    }

    public void PlayJumpSFX()
    {
        PlaySFX(jumpSFX);
    }

    public void PlayTakeSFX()
    {
        PlaySFX(takeSFX);
    }

    void PlaySFX(AudioClip clip)
    {
        if (audioSource == null || clip == null)
            return;

        audioSource.PlayOneShot(clip, sfxVolume);
    }
}