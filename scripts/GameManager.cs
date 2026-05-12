using System.Collections.Generic;
using TMPro;  
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    // ── Timer ─────────────────────────────────────────────────────────────────
    [Header("Timer")]
    [SerializeField] float           timeLimit  = 60f;   
    [SerializeField] TextMeshProUGUI timerText;          

    float elapsed;
    bool  timerRunning;

    public float Elapsed   => elapsed;
    public float Remaining => Mathf.Max(0f, timeLimit - elapsed);

    // ── Game Over ─────────────────────────────────────────────────────────────
    [Header("Game Over")]
    [SerializeField] GameObject gameOverPanel;
    [SerializeField] GameObject gameOverReasonTextPoo;    
    [SerializeField] GameObject gameOverReasonTextPuke;
    [SerializeField] GameObject gameOverReasonTextTime;
    [SerializeField] bool freezeOnGameOver = true;

    bool gameOver;

    // ── Win Condition ─────────────────────────────────────────────────────────
    [Header("Win Condition")]
    [SerializeField] GameObject youWinPanel;
    [SerializeField] int dirtyToWin = 11;
    [SerializeField] int destroyToWin = 5;
    public bool IsGameOver => gameOver;


    // ── Destroyed counter ─────────────────────────────────────────────────────────
    [Header("Destroyed objects")]
    [SerializeField] TextMeshProUGUI destroyCountText;
    public int DestroyedCount { get; private set; }
    HashSet<GameObject> destroyedObjects = new HashSet<GameObject>();

    // ── Dirty counter ─────────────────────────────────────────────────────────
    [Header("Dirty Surfaces")]
    [SerializeField] TextMeshProUGUI dirtyCountText;
    public int DirtySurfaceCount { get; private set; }
    HashSet<GameObject> dirtiedObjects = new HashSet<GameObject>();

    // ─────────────────────────────────────────────────────────────────────────

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        // Make sure the game over panel starts hidden
        if (gameOverPanel != null) gameOverPanel.SetActive(false);

        timerRunning = true;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
            ExitToMainMenu();

        if (!timerRunning) return;

        elapsed += Time.deltaTime;

        UpdateTimerUI();

        // Count-down game over
        if (timeLimit > 0f && elapsed >= timeLimit)
            TriggerGameOver("Time");

    }

    // ── Timer UI ──────────────────────────────────────────────────────────────

    void UpdateTimerUI()
    {
        if (timerText == null) return;

        float display = timeLimit > 0f ? Remaining : elapsed;
        int   mins    = Mathf.FloorToInt(display / 60f);
        int   secs    = Mathf.FloorToInt(display % 60f);
        timerText.text = $"{mins}:{secs:00}";
    }

    // ── Dirty hits ────────────────────────────────────────────────────────────

    public void RegisterDirtyHit(string surfaceTag, GameObject surface)
    {
        if (dirtiedObjects.Contains(surface)) return;

        dirtiedObjects.Add(surface);
        DirtySurfaceCount++;
        Debug.Log($"DIRTY HIT on '{surfaceTag}' — total: {DirtySurfaceCount}");

        if (dirtyCountText != null)
            dirtyCountText.text = "Defiled: " + DirtySurfaceCount + "/11";
        CheckWinCondition();

    }

    // ── Destruction hits ────────────────────────────────────────────────────────────

    public void RegisterDestroyed()
    {
        DestroyedCount++;
        Debug.Log($"DESTROYED — total: {DestroyedCount}");

        if (destroyCountText != null)
            destroyCountText.text = "Destroyed: " + DestroyedCount + "/5";

        CheckWinCondition();
    }

    // ── Win condition ────────────────────────────────────────────────────────────


    void CheckWinCondition()
    {
        if (DirtySurfaceCount >= dirtyToWin && DestroyedCount >= destroyToWin)
        {
            Debug.Log("YOU WIN!");
            gameOver = true;
            if (youWinPanel != null) youWinPanel.SetActive(true);
            timerRunning = false;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            if (freezeOnGameOver) Time.timeScale = 0f;
        }
    }


    // ── Game Over ─────────────────────────────────────────────────────────────

    /// <summary>Call with a reason string, e.g. "Time's up!" or "Too messy!"</summary>
    public void TriggerGameOver(string reason = "Game Over!")
    {
        if (gameOver) return;

        gameOver     = true;
        timerRunning = false;

        Debug.Log($"GAME OVER — {reason}");

        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(true);

            // Show the correct reason text
            if (gameOverReasonTextPoo != null) gameOverReasonTextPoo.SetActive(reason == "Poo");
            if (gameOverReasonTextPuke != null) gameOverReasonTextPuke.SetActive(reason == "Puke");
            if (gameOverReasonTextTime != null) gameOverReasonTextTime.SetActive(reason == "Time");

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }


        // Optionally freeze the game
        if (freezeOnGameOver)
            Time.timeScale = 0f;
    }

    // ── Scene reload (called via Invoke or a Restart button) ──────────────────

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // ── Exit to main menu ──────────────────

    public void ExitToMainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("TitleScreen"); // match your exact title scene name
    }
}
