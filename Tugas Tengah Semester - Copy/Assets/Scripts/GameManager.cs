using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Settings")]
    public float startingTime = 60f;
    public float timeBonus = 5f;

    [Header("HUD")]
    public TMP_Text timerText;
    public TMP_Text artifactText;

    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioSource sfxSource;
    public AudioClip gameplayBGM;
    public AudioClip gameOverSFX;

    [Header("Player Audio")]
    public PlayerAudio playerAudio;

    private float timeLeft;
    private int score;
    private int highScore;

    public bool IsGameOver { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1f;

        timeLeft = startingTime;
        score = 0;
        highScore = PlayerPrefs.GetInt("EchoesHighScore", 0);

        IsGameOver = false;

        // Cari PlayerAudio otomatis kalau slot Inspector belum diisi.
        if (playerAudio == null)
            playerAudio = FindObjectOfType<PlayerAudio>();

        if (gameOverPanel != null)
            gameOverPanel.SetActive(false);

        // Start gameplay BGM.
        if (musicSource != null && gameplayBGM != null)
        {
            musicSource.clip = gameplayBGM;
            musicSource.loop = true;
            musicSource.Play();
        }

        UpdateHUD();
    }

    void Update()
    {
        if (IsGameOver) return;

        timeLeft -= Time.deltaTime;

        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }

        UpdateHUD();
    }

    public void CollectArtifact()
    {
        if (IsGameOver) return;

        score++;
        timeLeft += timeBonus;

        // Play artifact pickup sound.
        if (playerAudio != null)
            playerAudio.PlayTakeSFX();

        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("EchoesHighScore", highScore);
            PlayerPrefs.Save();
        }

        UpdateHUD();

        if (ArtifactSpawner.Instance != null)
            ArtifactSpawner.Instance.ArtifactCollected();
    }

    void UpdateHUD()
    {
        if (timerText != null)
            timerText.text = "TIME LEFT\n" + Mathf.CeilToInt(timeLeft) + "s";

        if (artifactText != null)
            artifactText.text = "ARTIFACTS\n" + score;
    }

    void EndGame()
    {
        IsGameOver = true;

        if (finalScoreText != null)
            finalScoreText.text = "Artifacts Collected: " + score;

        if (highScoreText != null)
            highScoreText.text = "Best Score: " + highScore;

        if (gameOverPanel != null)
            gameOverPanel.SetActive(true);

        // Stop gameplay BGM and play game-over sound.
        if (musicSource != null)
            musicSource.Stop();

        if (sfxSource != null && gameOverSFX != null)
            sfxSource.PlayOneShot(gameOverSFX);

        Time.timeScale = 0f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("MainMenu");
    }
}