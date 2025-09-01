using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("References")]
    public MenuUI menuUI;   // Drag in inspector (but will also auto-find after reload)

    [Header("Audio")]
    public AudioSource musicSource;
    public AudioClip[] musicTracks; // 0: menu, 1: gameplay, 2: game over

    [Header("Settings")]
    public float gameOverDelay = 2f;

    public enum GameState { MainMenu, Playing, Paused, GameOver }
    private GameState currentState = GameState.MainMenu;

    private GameTimer gameTimer;
    private ScoreManager scoreManager;

    public static GameManager Instance { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            SceneManager.sceneLoaded += OnSceneLoaded;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        // Re-find scene references after reload
        menuUI = FindObjectOfType<MenuUI>();
        gameTimer = FindObjectOfType<GameTimer>();
        scoreManager = FindObjectOfType<ScoreManager>();

        // Reset to Main Menu when scene reloads
        SetGameState(GameState.MainMenu);
    }

    void Start()
    {
        SetGameState(GameState.MainMenu);
    }

    void Update()
    {
        HandleInput();
    }

    void HandleInput()
    {
        if (currentState == GameState.MainMenu && Input.anyKeyDown)
        {
            StartGame();
        }
        else if (currentState == GameState.Playing && Input.GetKeyDown(KeyCode.Escape))
        {
            PauseGame();
        }
        else if (currentState == GameState.Paused && Input.GetKeyDown(KeyCode.Escape))
        {
            ResumeGame();
        }
        else if (currentState == GameState.GameOver && Input.anyKeyDown)
        {
            RestartGame();
        }
    }

    void OnEnable()
    {
        if (gameTimer) gameTimer.OnTimeOut += HandleGameOver;
    }

    void OnDisable()
    {
        if (gameTimer) gameTimer.OnTimeOut -= HandleGameOver;
    }

    public void StartGame()
    {
        SetGameState(GameState.Playing);
        Time.timeScale = 1f;
    }

    public void PauseGame()
    {
        if (currentState != GameState.Playing) return;
        SetGameState(GameState.Paused);
        Time.timeScale = 0f;
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;
        SetGameState(GameState.Playing);
        Time.timeScale = 1f;
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void QuitToMenu()
    {
        Time.timeScale = 1f;
        SetGameState(GameState.MainMenu);
    }

    void HandleGameOver()
    {
        StartCoroutine(GameOverSequence());
    }

    IEnumerator GameOverSequence()
    {
        yield return new WaitForSeconds(gameOverDelay);
        SetGameState(GameState.GameOver);
    }

    void SetGameState(GameState newState)
    {
        currentState = newState;

        if (menuUI) menuUI.OnGameStateChanged(newState);

        UpdateMusic(newState);
    }

    void UpdateMusic(GameState state)
    {
        if (!musicSource || musicTracks == null) return;

        AudioClip targetClip = null;
        switch (state)
        {
            case GameState.MainMenu: targetClip = musicTracks.Length > 0 ? musicTracks[0] : null; break;
            case GameState.Playing:  targetClip = musicTracks.Length > 1 ? musicTracks[1] : null; break;
            case GameState.GameOver: targetClip = musicTracks.Length > 2 ? musicTracks[2] : null; break;
        }

        if (targetClip && musicSource.clip != targetClip)
        {
            musicSource.clip = targetClip;
            musicSource.Play();
        }
    }

    public GameState CurrentState => currentState;
    public bool IsGameActive => currentState == GameState.Playing;
}
