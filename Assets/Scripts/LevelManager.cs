using System.Collections;
using UnityEngine;

[System.Serializable]
public class LevelData
{
    public string levelName = "Floor 1";
    public int windowsRequired = 3;        // Windows to clean to pass level
    public float timeLimit = 60f;          // Seconds for this level
    public float hazardSpawnRate = 1f;     // Multiplier for hazard spawning
    public Color skyColor = Color.blue;    // Sky tint for this level
}

public class LevelManager : MonoBehaviour
{
    // ---------------------------- Y placement modes ----------------------------
    public enum SpawnYMode { FromAnchor, FromCameraTop, RandomRange }

    // ---------------------------- Level progression ---------------------------
    [Header("Level Progression")]
    public LevelData[] levels = new LevelData[10]; // Default 10 levels

    [Header("Current Level Info")]
    [SerializeField] private int currentLevelIndex = 0;
    [SerializeField] private int windowsCleaned = 0;

    // ------------------------------- UI refs ----------------------------------
    [Header("UI References")]
    public TMPro.TMP_Text levelText;
    public TMPro.TMP_Text windowsText;
    public GameObject levelCompletePanel;
    public TMPro.TMP_Text levelCompleteText;

    [Header("Progression")]
    public float levelCompleteDelay = 2f;
    public float bonusTimeForCompletion = 10f;

    // --------------------------- Window Spawning -------------------------------
    [Header("Window Spawning")]
    public CleanableWindow windowPrefab;
    public Transform windowParent;

    [Min(1)] public int windowsPerRow = 3;
    public float columnSpacing = 2f;       // Horizontal spacing between windows
    public float rowHeight = 2f;           // Vertical spacing between rows (positive steps down)

    [Tooltip("How to place Y for spawned windows.")]
    public SpawnYMode yMode = SpawnYMode.FromAnchor;

    [Tooltip("Top-left anchor for FromAnchor mode (X is used for centering/left origin, Y is the top row).")]
    public Transform yAnchor;

    [Tooltip("Padding below the camera top when using FromCameraTop mode.")]
    public float cameraTopPadding = 1.0f;

    [Tooltip("Used in RandomRange mode (world Y).")]
    public Vector2 yRandomRange = new Vector2(-2f, 2f);

    [Tooltip("Center each row horizontally around the anchor/camera X.")]
    public bool centerRowsHorizontally = true;

    [Header("Optional Bounds")]
    [Tooltip("If assigned, spawned window positions are clamped to this BoxCollider2D bounds.")]
    public BoxCollider2D levelBounds;

    // ----------------------------- Events -------------------------------------
    public System.Action<int> OnLevelChanged;
    public System.Action<LevelData> OnNewLevel;
    public System.Action OnAllLevelsComplete;

    // ----------------------------- Internals ----------------------------------
    private GameTimer gameTimer;
    private HazardSpawner hazardSpawner;
    private Camera mainCamera;
    private int highScore = 0;

    // Singleton instance
    public static LevelManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;

        // Create default levels if not set up
        if (levels == null || levels.Length == 0)
        {
            levels = new LevelData[10];
        }
        if (levels[0] == null || levels[0].windowsRequired == 0)
        {
            SetupDefaultLevels();
        }

        gameTimer = FindObjectOfType<GameTimer>();
        hazardSpawner = FindObjectOfType<HazardSpawner>();
        mainCamera = Camera.main;
    }

    void Start()
    {
        StartLevel(0);
    }

    // --------------------------- Defaults generator ---------------------------
    void SetupDefaultLevels()
    {
        for (int i = 0; i < levels.Length; i++)
        {
            levels[i] = new LevelData
            {
                levelName = $"Floor {i + 1}",
                windowsRequired = 3 + i,                        // More windows each floor
                timeLimit = 60f + (i * 10f),                    // More time each floor
                hazardSpawnRate = 1f + (i * 0.3f),              // More hazards each floor
                skyColor = Color.Lerp(Color.blue, new Color(1f, 0.5f, 0f), i / 10f)
            };
        }
    }

    // -------------------------------- API -------------------------------------
    public void StartLevel(int levelIndex)
    {
        if (levelIndex >= levels.Length)
        {
            // All levels complete!
            OnAllLevelsComplete?.Invoke();
            return;
        }

        currentLevelIndex = levelIndex;
        windowsCleaned = 0;

        LevelData level = levels[levelIndex];

        // Clear old windows
        if (windowParent != null)
        {
            for (int i = windowParent.childCount - 1; i >= 0; i--)
                Destroy(windowParent.GetChild(i).gameObject);
        }

        // Spawn new windows for this level
        for (int i = 0; i < level.windowsRequired; i++)
        {
            Vector3 pos = ComputeWindowSpawnPos(i);
            if (levelBounds) pos = ClampToLevelBounds(pos);

            CleanableWindow newWindow = Instantiate(windowPrefab, pos, Quaternion.identity, windowParent);

            // Optional: register with ScoreManager (if you use it)
            if (ScoreManager.Instance != null)
                ScoreManager.Instance.RegisterWindow(newWindow);
        }

        // Update UI
        UpdateLevelUI();

        // Apply level settings
        ApplyLevelSettings(level);

        // Notify listeners
        OnLevelChanged?.Invoke(levelIndex);
        OnNewLevel?.Invoke(level);

        Debug.Log($"Started {level.levelName} - Need {level.windowsRequired} windows");
    }

    void ApplyLevelSettings(LevelData level)
    {
        // Update timer: set to the new level's time limit
        if (gameTimer)
        {
            gameTimer.AddSeconds(level.timeLimit - gameTimer.TimeRemaining);
        }

        // Update hazard spawn rate (assumes your spawner exposes baseInterval)
        if (hazardSpawner)
        {
            // If your spawner has a public 'baseInterval', this works:
            hazardSpawner.baseInterval = 0.8f / Mathf.Max(0.01f, level.hazardSpawnRate);

            // If 'baseInterval' is private in your project, expose it via a
            // public property or method (e.g., hazardSpawner.SetBaseInterval(...)).
        }

        // Update sky color
        if (mainCamera)
        {
            mainCamera.backgroundColor = level.skyColor;
        }
    }

    public void OnWindowCleaned(CleanableWindow window)
    {
        windowsCleaned++;
        UpdateLevelUI();

        LevelData currentLevel = levels[currentLevelIndex];

        if (windowsCleaned >= currentLevel.windowsRequired)
        {
            // Level complete!
            StartCoroutine(LevelCompleteSequence());
        }
    }

    IEnumerator LevelCompleteSequence()
    {
        // Show level complete message
        if (levelCompletePanel)
        {
            levelCompletePanel.SetActive(true);
            if (levelCompleteText)
                levelCompleteText.text = $"{levels[currentLevelIndex].levelName} Complete!";
        }

        // Add bonus time
        if (gameTimer)
            gameTimer.AddSeconds(bonusTimeForCompletion);

        yield return new WaitForSeconds(levelCompleteDelay);

        // Hide message
        if (levelCompletePanel)
            levelCompletePanel.SetActive(false);

        // Start next level
        StartLevel(currentLevelIndex + 1);
    }

    void UpdateLevelUI()
    {
        if (levelText)
            levelText.text = levels[currentLevelIndex].levelName;

        if (windowsText)
        {
            LevelData level = levels[currentLevelIndex];
            windowsText.text = $"Windows: {windowsCleaned}/{level.windowsRequired}";
        }
    }

    void LoadHighScore()
    {
        highScore = PlayerPrefs.GetInt("HighScore", 0);
    }

    public void SaveHighScore(int score)
    {
        if (score > highScore)
        {
            highScore = score;
            PlayerPrefs.SetInt("HighScore", highScore);
            PlayerPrefs.Save();
        }
    }

    // ------------------------- Spawn position helpers -------------------------
    private Vector3 ComputeWindowSpawnPos(int index)
    {
        // Column and row (0-based)
        int col = index % Mathf.Max(1, windowsPerRow);
        int row = index / Mathf.Max(1, windowsPerRow);

        // ----- X placement -----
        float x;
        if (centerRowsHorizontally)
        {
            // center the row around anchor/camera X
            float rowWidth = (Mathf.Max(1, windowsPerRow) - 1) * columnSpacing;
            float leftX = -rowWidth * 0.5f;
            x = leftX + col * columnSpacing;

            // shift to anchor X if provided
            if (yAnchor) x += yAnchor.position.x;
        }
        else
        {
            // start at anchor.x (or 0) and step to the right
            float startX = yAnchor ? yAnchor.position.x : 0f;
            x = startX + col * columnSpacing;
        }

        // ----- Y placement -----
        float y = 0f;
        switch (yMode)
        {
            case SpawnYMode.FromAnchor:
            {
                float startY = yAnchor ? yAnchor.position.y : 0f;
                // Positive rowHeight steps downward; use negative rowHeight to step up
                y = startY - row * rowHeight;
                break;
            }
            case SpawnYMode.FromCameraTop:
            {
                Camera cam = Camera.main;
                float top = cam.transform.position.y + cam.orthographicSize;
                float startY = top - cameraTopPadding;
                y = startY - row * rowHeight;
                break;
            }
            case SpawnYMode.RandomRange:
            default:
            {
                y = Random.Range(yRandomRange.x, yRandomRange.y);
                break;
            }
        }

        return new Vector3(x, y, 0f);
    }

    private Vector3 ClampToLevelBounds(Vector3 p)
    {
        if (!levelBounds) return p;

        Bounds b = levelBounds.bounds;
        p.x = Mathf.Clamp(p.x, b.min.x, b.max.x);
        p.y = Mathf.Clamp(p.y, b.min.y, b.max.y);
        return p;
    }

    // ------------------------------- Getters ----------------------------------
    public LevelData CurrentLevel => levels[currentLevelIndex];
    public int CurrentLevelIndex => currentLevelIndex;
    public int WindowsCleaned => windowsCleaned;
    public int HighScore => highScore;
}
