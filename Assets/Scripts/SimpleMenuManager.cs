using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class SimpleMenuManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenuPanel;
    public GameObject gameplayPanel;
    public GameObject pausePanel;
    public GameObject gameOverPanel;
    
    [Header("Texts")]
    public TMP_Text finalScoreText;
    public TMP_Text highScoreText;
    
    public enum GameState { Menu, Playing, Paused, GameOver }
    public GameState currentState = GameState.Menu;
    
    private int highScore = 0;
    
    void Start()
    {
        LoadHighScore();
        ShowMainMenu();
        
        // Pause the game initially
        Time.timeScale = 0f;
    }
    
    void Update()
    {
        HandleInput();
        
        // Flash the "Press Any Key" text
        if (currentState == GameState.Menu && mainMenuPanel)
        {
            var startText = mainMenuPanel.GetComponentInChildren<TMP_Text>();
            if (startText && startText.name.Contains("Start"))
            {
                float alpha = (Mathf.Sin(Time.unscaledTime * 3f) + 1f) * 0.5f;
                Color c = startText.color;
                c.a = Mathf.Lerp(0.5f, 1f, alpha);
                startText.color = c;
            }
        }
    }
    
    void HandleInput()
    {
        if (currentState == GameState.Menu)
        {
            if (Input.anyKeyDown)
            {
                StartGame();
            }
        }
        else if (currentState == GameState.Playing)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                PauseGame();
            }
        }
        else if (currentState == GameState.Paused)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                ResumeGame();
            }
        }
        else if (currentState == GameState.GameOver)
        {
            if (Input.anyKeyDown)
            {
                RestartGame();
            }
        }
    }
    
    public void StartGame()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f;
        
        SetPanelActive(mainMenuPanel, false);
        SetPanelActive(gameplayPanel, true);
        SetPanelActive(pausePanel, false);
        SetPanelActive(gameOverPanel, false);
        
        // Subscribe to timer end
        var timer = FindObjectOfType<GameTimer>();
        if (timer) timer.OnTimeOut += ShowGameOver;
    }
    
    public void PauseGame()
    {
        currentState = GameState.Paused;
        Time.timeScale = 0f;
        
        SetPanelActive(pausePanel, true);
    }
    
    public void ResumeGame()
    {
        currentState = GameState.Playing;
        Time.timeScale = 1f;
        
        SetPanelActive(pausePanel, false);
    }
    
    public void ShowGameOver()
    {
        currentState = GameState.GameOver;
        
        SetPanelActive(gameplayPanel, false);
        SetPanelActive(gameOverPanel, true);
        
        // Update scores
        var scoreManager = FindObjectOfType<ScoreManager>();
        if (scoreManager)
        {
            int currentScore = scoreManager.CurrentScore;
            
            if (finalScoreText)
                finalScoreText.text = "Score: " + currentScore;
            
            if (currentScore > highScore)
            {
                highScore = currentScore;
                SaveHighScore();
            }
        }
        
        UpdateHighScoreDisplay();
    }
    
    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void ShowMainMenu()
    {
        currentState = GameState.Menu;
        Time.timeScale = 0f;
        
        SetPanelActive(mainMenuPanel, true);
        SetPanelActive(gameplayPanel, false);
        SetPanelActive(pausePanel, false);
        SetPanelActive(gameOverPanel, false);
        
        UpdateHighScoreDisplay();
    }
    
    void SetPanelActive(GameObject panel, bool active)
    {
        if (panel) panel.SetActive(active);
    }
    
    void UpdateHighScoreDisplay()
    {
        if (highScoreText)
            highScoreText.text = "High Score: " + highScore;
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
    
    // Button methods (assign these to UI buttons)
    public void OnResumeClicked() => ResumeGame();
    public void OnRestartClicked() => RestartGame();
    public void OnQuitClicked() => ShowMainMenu();
}