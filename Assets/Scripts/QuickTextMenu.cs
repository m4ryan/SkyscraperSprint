using UnityEngine;
using UnityEngine.SceneManagement;

public class QuickTestMenu : MonoBehaviour
{
    bool gameStarted = false;
    bool gamePaused = false;
    bool gameOver = false;
    
    void Start()
    {
        Time.timeScale = 0f; // Start paused
    }
    
    void Update()
    {
        if (!gameStarted && Input.anyKeyDown)
        {
            StartGame();
        }
        else if (gameStarted && !gameOver && Input.GetKeyDown(KeyCode.Escape))
        {
            TogglePause();
        }
        else if (gameOver && Input.anyKeyDown)
        {
            RestartGame();
        }
        
        // Check for game over
        var timer = FindObjectOfType<GameTimer>();
        if (timer && timer.TimeRemaining <= 0 && !gameOver)
        {
            GameOver();
        }
    }
    
    void OnGUI()
    {
        // Simple UI using Unity's old OnGUI system - works immediately
        GUIStyle bigStyle = new GUIStyle(GUI.skin.label);
        bigStyle.fontSize = 48;
        bigStyle.normal.textColor = Color.white;
        bigStyle.alignment = TextAnchor.MiddleCenter;
        
        GUIStyle normalStyle = new GUIStyle(GUI.skin.label);
        normalStyle.fontSize = 24;
        normalStyle.normal.textColor = Color.white;
        normalStyle.alignment = TextAnchor.MiddleCenter;
        
        if (!gameStarted)
        {
            // Main Menu
            GUI.Label(new Rect(0, Screen.height/2 - 100, Screen.width, 100), "SKYSCRAPER SPRINT", bigStyle);
            
            // Flashing text
            float alpha = (Mathf.Sin(Time.unscaledTime * 3f) + 1f) * 0.5f;
            Color flashColor = Color.Lerp(Color.gray, Color.white, alpha);
            normalStyle.normal.textColor = flashColor;
            GUI.Label(new Rect(0, Screen.height/2, Screen.width, 50), "PRESS ANY KEY TO START", normalStyle);
        }
        else if (gamePaused)
        {
            // Pause Menu
            GUI.Label(new Rect(0, Screen.height/2 - 100, Screen.width, 100), "PAUSED", bigStyle);
            GUI.Label(new Rect(0, Screen.height/2, Screen.width, 50), "PRESS ESC TO RESUME", normalStyle);
            
            if (GUI.Button(new Rect(Screen.width/2 - 100, Screen.height/2 + 50, 200, 50), "RESTART"))
            {
                RestartGame();
            }
        }
        else if (gameOver)
        {
            // Game Over
            GUI.Label(new Rect(0, Screen.height/2 - 100, Screen.width, 100), "GAME OVER", bigStyle);
            
            var scoreManager = FindObjectOfType<ScoreManager>();
            if (scoreManager)
            {
                GUI.Label(new Rect(0, Screen.height/2 - 25, Screen.width, 50), "Score: " + scoreManager.CurrentScore, normalStyle);
            }
            
            // Flashing restart text
            float alpha = (Mathf.Sin(Time.unscaledTime * 3f) + 1f) * 0.5f;
            Color flashColor = Color.Lerp(Color.gray, Color.white, alpha);
            normalStyle.normal.textColor = flashColor;
            GUI.Label(new Rect(0, Screen.height/2 + 25, Screen.width, 50), "PRESS ANY KEY TO RESTART", normalStyle);
        }
    }
    
    void StartGame()
    {
        gameStarted = true;
        Time.timeScale = 1f;
    }
    
    void TogglePause()
    {
        gamePaused = !gamePaused;
        Time.timeScale = gamePaused ? 0f : 1f;
    }
    
    void GameOver()
    {
        gameOver = true;
        Time.timeScale = 1f;
    }
    
    void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}