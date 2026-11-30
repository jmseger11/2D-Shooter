using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ManageShooterGame : MonoBehaviour
{
    public float timer;
    public float elapsedTime;
    public float difficulty = 1f;
    public float timerThreshold = 5f;

    [SerializeField] private TMP_Text playerNameText;
    [SerializeField] private TMP_Text levelText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private GameObject pauseTextObject;

    private ManagePlayerHealth playerHealth;
    private string playerName = "Player";
    private bool isPaused = false;
    private bool isEnding = false;

    public float EnemySpeedMultiplier { get; private set; } = 1f;
    public float SpawnIntervalSeconds { get; private set; } = 4f;

    private void Start()
    {
        Time.timeScale = 1f;
        timer = 0f;
        elapsedTime = 0f;
        difficulty = 1f;
        timerThreshold = 5f;

        playerHealth = FindFirstObjectByType<ManagePlayerHealth>();

        if (PreferencesManager.Instance != null)
        {
            playerName = PreferencesManager.Instance.PlayerName;
            EnemySpeedMultiplier = PreferencesManager.Instance.EnemySpeedMultiplier;
            float spawnsPerMinute = Mathf.Clamp(PreferencesManager.Instance.SpawnsPerMinute, 1f, 15f);
            SpawnIntervalSeconds = 60f / spawnsPerMinute;
        }

        if (pauseTextObject != null)
        {
            pauseTextObject.SetActive(false);
        }

        UpdateHUD();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && !isEnding)
        {
            TogglePause();
        }

        if (isPaused || isEnding)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        timer += Time.deltaTime;

        if (timer >= timerThreshold)
        {
            difficulty++;
            Debug.Log("Difficulty level: " + difficulty);
            timer = 0f;
        }

        UpdateHUD();
    }

    public void TogglePause()
    {
        isPaused = !isPaused;
        Time.timeScale = isPaused ? 0f : 1f;

        if (pauseTextObject != null)
        {
            pauseTextObject.SetActive(isPaused);
        }
    }

    public void EndGame()
    {
        if (isEnding)
        {
            return;
        }

        isEnding = true;
        Time.timeScale = 1f;

        int currentScore = playerHealth != null ? playerHealth.score : 0;
        int currentLevel = Mathf.FloorToInt(difficulty);

        if (GameSessionData.Instance != null)
        {
            GameSessionData.Instance.RecordRun(playerName, currentLevel, currentScore, elapsedTime);
        }

        SceneManager.LoadScene("exit");
    }

    private void UpdateHUD()
    {
        if (playerNameText != null)
        {
            playerNameText.text = "Player: " + playerName;
        }

        if (levelText != null)
        {
            levelText.text = "Level: " + Mathf.FloorToInt(difficulty);
        }

        if (timerText != null)
        {
            timerText.text = "Time: " + elapsedTime.ToString("F1") + "s";
        }
    }
}