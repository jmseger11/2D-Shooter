using UnityEngine;

public class GameSessionData : MonoBehaviour
{
    public static GameSessionData Instance { get; private set; }

    public string PlayerName { get; set; } = "Player";
    public int FinalLevel { get; set; } = 1;
    public int FinalScore { get; set; } = 0;
    public float FinalTime { get; set; } = 0f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void RecordRun(string playerName, int level, int score, float elapsedTime)
    {
        PlayerName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim();
        FinalLevel = level;
        FinalScore = score;
        FinalTime = elapsedTime;
    }
}