using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class MenuUI : MonoBehaviour
{
    [Header("Main Menu")]
    public GameObject mainMenuPanel;
    public TMP_Text titleText;
    public TMP_Text startPromptText;
    public TMP_Text highScoreText;
    
    [Header("Game Over")]
    public GameObject gameOverPanel;
    public TMP_Text gameOverTitle;
    public TMP_Text finalScoreText;
    public TMP_Text newHighScoreText;
    public TMP_Text restartPromptText;
    
    [Header("Pause Menu")]
    public GameObject pauseMenuPanel;
    public Button resumeButton;
    public Button restartButton;
    public Button quitButton;
    
    [Header("Animation")]
    public float flashSpeed = 2f;

    private ScoreManager scoreManager;
    private int highScore = 0;

    void Awake()
    {
        scoreManager = FindObjectOfType<ScoreManager>();
        LoadHighScore();

        // Setup button events
        if (resumeButton) resumeButton.onClick.AddListener(() => GameManager.Instance.ResumeGame());
        if (restartButton) restartButton.onClick.AddListener(() => GameManager.Instance.RestartGame());
        if (quitButton) quitButton.onClick.AddListener(() => GameManager.Instance.QuitToMenu());
    }

    void Start()
    {
        UpdateHighScoreDisplay();

        // Subscribe to score changes
        if (scoreManager)
        {
            scoreManager.OnScoreChanged += UpdateFinalScore;
        }
    }

    void Update()
    {
        // Flash the start prompt text
        if (startPromptText && mainMenuPanel.activeInHierarchy)
        {
            float alpha = (Mathf.Sin(Time.time * flashSpeed) + 1f) * 0.5f;
            Color color = startPromptText.color;
            color.a = Mathf.Lerp(0.5f, 1f, alpha);
            startPromptText.color = color;
        }

        // Flash the restart prompt text
        if (restartPromptText && gameOverPanel.activeInHierarchy)
        {
            float alpha = (Mathf.Sin(Time.time * flashSpeed) + 1f) * 0.5f;
            Color color = restartPromptText.color;
            color.a = Mathf.Lerp(0.5f, 1f, alpha);
            restartPromptText.color = color;
        }
    }

    public void ShowMainMenu()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(true);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);

        UpdateHighScoreDisplay();
    }

    public void ShowGameOver()
    {
        if (gameOverPanel) gameOverPanel.SetActive(true);
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);

        UpdateFinalScore(scoreManager ? scoreManager.CurrentScore : 0);
        CheckForNewHighScore();
    }

    public void ShowPauseMenu()
    {
        if (pauseMenuPanel) pauseMenuPanel.SetActive(true);
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
    }

    public void HideAllMenus()
    {
        if (mainMenuPanel) mainMenuPanel.SetActive(false);
        if (gameOverPanel) gameOverPanel.SetActive(false);
        if (pauseMenuPanel) pauseMenuPanel.SetActive(false);
    }

    void UpdateHighScoreDisplay()
    {
        if (highScoreText)
        {
            highScoreText.text = $"High Score: {highScore}";
        }
    }

    void UpdateFinalScore(int score)
    {
        if (finalScoreText)
        {
            finalScoreText.text = $"Final Score: {score}";
        }
    }

    void CheckForNewHighScore()
    {
        if (!scoreManager) return;

        int currentScore = scoreManager.CurrentScore;
        bool isNewHighScore = currentScore > highScore;

        if (isNewHighScore)
        {
            highScore = currentScore;
            SaveHighScore();

            if (newHighScoreText)
            {
                newHighScoreText.gameObject.SetActive(true);
                newHighScoreText.text = "NEW HIGH SCORE!";
            }
        }
        else
        {
            if (newHighScoreText)
            {
                newHighScoreText.gameObject.SetActive(false);
            }
        }
    }

    void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    void SaveHighScore()
    {
        PlayerPrefs.SetInt("HighScore", highScore);
        PlayerPrefs.Save();
    }

    // Called by GameManager
    public void OnGameStateChanged(GameManager.GameState newState)
    {
        switch (newState)
        {
            case GameManager.GameState.MainMenu:
                ShowMainMenu();
                break;
            case GameManager.GameState.Playing:
                HideAllMenus();
                break;
            case GameManager.GameState.Paused:
                ShowPauseMenu();
                break;
            case GameManager.GameState.GameOver:
                ShowGameOver();
                break;
        }
    }
}
