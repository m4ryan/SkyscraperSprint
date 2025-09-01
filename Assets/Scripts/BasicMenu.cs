using UnityEngine;
using UnityEngine.SceneManagement;

public class BasicMenu : MonoBehaviour
{
    private bool gameStarted = false;
    private bool isPaused = false;
    
    void Start()
    {
        Time.timeScale = 0f;
    }
    
    void Update()
    {
        if (!gameStarted)
        {
            if (Input.anyKeyDown)
            {
                gameStarted = true;
                Time.timeScale = 1f;
            }
        }
        else if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (isPaused)
            {
                isPaused = false;
                Time.timeScale = 1f;
            }
            else
            {
                isPaused = true;
                Time.timeScale = 0f;
            }
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
    
    void OnGUI()
    {
        if (!gameStarted)
        {
            GUI.Label(new Rect(10, 10, 400, 50), "SKYSCRAPER SPRINT - Press Any Key");
        }
        else if (isPaused)
        {
            GUI.Label(new Rect(10, 10, 400, 50), "PAUSED - ESC to resume, R to restart");
        }
    }
}