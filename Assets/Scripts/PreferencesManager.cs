using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class PreferencesManager : MonoBehaviour
{
    public static PreferencesManager Instance { get; private set; }

    [Header("UI References (Optional if auto-wired)")]
    [SerializeField] private TMP_InputField playerNameInput;
    [SerializeField] private TMP_Dropdown enemySpeedDropdown;
    [SerializeField] private Slider spawnRateSlider;
    [SerializeField] private TMP_Text spawnRateLabel;

    public string PlayerName { get; private set; } = "Player";
    public float EnemySpeedMultiplier { get; private set; } = 1f;
    public int EnemySpeedIndex { get; private set; } = 1; // 0 = Slow, 1 = Normal, 2 = Fast
    public float SpawnsPerMinute { get; private set; } = 12f; // 1 to 15 per minute

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
        LoadPreferences();
    }

    private void Start()
    {
        SetupUI();
    }

    public void LoadPreferences()
    {
        PlayerName = PlayerPrefs.GetString("PlayerName", "Player");
        EnemySpeedIndex = PlayerPrefs.GetInt("EnemySpeedIndex", 1);
        EnemySpeedMultiplier = PlayerPrefs.GetFloat("EnemySpeedMultiplier", 1f);
        SpawnsPerMinute = Mathf.Clamp(PlayerPrefs.GetFloat("SpawnsPerMinute", 12f), 1f, 15f);
    }

    private void SetupUI()
    {
        if (playerNameInput != null)
        {
            playerNameInput.text = PlayerName;
        }

        if (enemySpeedDropdown != null)
        {
            enemySpeedDropdown.ClearOptions();
            enemySpeedDropdown.AddOptions(new System.Collections.Generic.List<string>
            {
                "Slow",
                "Normal",
                "Fast"
            });
            enemySpeedDropdown.value = Mathf.Clamp(EnemySpeedIndex, 0, 2);
            enemySpeedDropdown.RefreshShownValue();
        }

        if (spawnRateSlider != null)
        {
            spawnRateSlider.minValue = 1f;
            spawnRateSlider.maxValue = 15f;
            spawnRateSlider.wholeNumbers = true;
            spawnRateSlider.value = SpawnsPerMinute;
            spawnRateSlider.onValueChanged.AddListener(OnSpawnRateChanged);
        }

        UpdateSpawnRateLabel(SpawnsPerMinute);
    }

    public void OnSpawnRateChanged(float value)
    {
        SpawnsPerMinute = Mathf.Clamp(value, 1f, 15f);
        UpdateSpawnRateLabel(SpawnsPerMinute);
    }

    private void UpdateSpawnRateLabel(float value)
    {
        if (spawnRateLabel != null)
        {
            spawnRateLabel.text = $"Spawn Rate: {Mathf.RoundToInt(value)} / min";
        }
    }

    public void SaveAndStartGame()
    {
        if (playerNameInput != null)
        {
            string enteredName = playerNameInput.text.Trim();
            PlayerName = string.IsNullOrEmpty(enteredName) ? "Player" : enteredName;
        }

        if (enemySpeedDropdown != null)
        {
            EnemySpeedIndex = enemySpeedDropdown.value;
            EnemySpeedMultiplier = EnemySpeedIndex switch
            {
                0 => 0.65f, // Slow
                1 => 1.0f,  // Normal
                2 => 1.5f,  // Fast
                _ => 1.0f
            };
        }

        if (spawnRateSlider != null)
        {
            SpawnsPerMinute = Mathf.Clamp(spawnRateSlider.value, 1f, 15f);
        }

        PlayerPrefs.SetString("PlayerName", PlayerName);
        PlayerPrefs.SetInt("EnemySpeedIndex", EnemySpeedIndex);
        PlayerPrefs.SetFloat("EnemySpeedMultiplier", EnemySpeedMultiplier);
        PlayerPrefs.SetFloat("SpawnsPerMinute", SpawnsPerMinute);
        PlayerPrefs.Save();

        Time.timeScale = 1f;
        SceneManager.LoadScene("game");
    }
}