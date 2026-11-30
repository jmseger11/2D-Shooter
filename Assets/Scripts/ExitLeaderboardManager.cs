using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;
using TMPro;

public class ExitLeaderboardManager : MonoBehaviour
{
    private const string DefaultUpdateUrl = "http://104.129.130.168/updateShooters.php";
    private const string DefaultGetUrl = "http://104.129.130.168/getShooters.php";

    [SerializeField] private TMP_Text playerSummaryText;
    [SerializeField] private TMP_Text topFiveText;

    [SerializeField] private string updateUrl = DefaultUpdateUrl;
    [SerializeField] private string getUrl = DefaultGetUrl;

    private sealed class AcceptAnyCertificateHandler : CertificateHandler
    {
        protected override bool ValidateCertificate(byte[] certificateData)
        {
            return true;
        }
    }

    private void Start()
    {
        string playerName = "Player";
        int level = 1;
        int score = 0;
        float elapsedTime = 0f;

        if (GameSessionData.Instance != null)
        {
            playerName = GameSessionData.Instance.PlayerName;
            level = GameSessionData.Instance.FinalLevel;
            score = GameSessionData.Instance.FinalScore;
            elapsedTime = GameSessionData.Instance.FinalTime;
        }
        else if (PreferencesManager.Instance != null)
        {
            playerName = PreferencesManager.Instance.PlayerName;
        }

        if (playerSummaryText != null)
        {
            playerSummaryText.text =
                $"Name: {playerName}\n" +
                $"Level: {level}\n" +
                $"Score: {score}\n" +
                $"Time: {elapsedTime:F1}s";
        }

        if (topFiveText != null)
        {
            topFiveText.fontSize = Mathf.Min(topFiveText.fontSize, 22f);
            topFiveText.text = "Top 5:\nLoading...";
        }

        StartCoroutine(SubmitAndLoadLeaderboard(playerName, level, score, elapsedTime));
    }

    private IEnumerator SubmitAndLoadLeaderboard(string playerName, int level, int score, float elapsedTime)
    {
        string escapedName = UnityWebRequest.EscapeURL(playerName);
        string fullUpdateUrl = $"{updateUrl}?name={escapedName}&level={level}&score={score}&time={elapsedTime:F2}";

        using (UnityWebRequest updateRequest = CreateRequest(fullUpdateUrl))
        {
            yield return updateRequest.SendWebRequest();

            if (updateRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"updateShooters.php error: {updateRequest.error}");
            }
        }

        using (UnityWebRequest getRequest = CreateRequest(getUrl))
        {
            yield return getRequest.SendWebRequest();

            if (getRequest.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning($"getShooters.php error: {getRequest.error}");
                if (topFiveText != null)
                {
                    topFiveText.text = "Top 5:\nCould not load leaderboard.";
                }
                yield break;
            }

            if (topFiveText != null)
            {
                string[] lines = getRequest.downloadHandler.text
                    .Split(new[] { "\r\n", "\n" }, System.StringSplitOptions.RemoveEmptyEntries)
                    .Take(5)
                    .ToArray();

                topFiveText.text = $"Top 5:\n{string.Join("\n", lines)}";
            }
        }
    }

    private UnityWebRequest CreateRequest(string url)
    {
        UnityWebRequest request = UnityWebRequest.Get(url);
        request.certificateHandler = new AcceptAnyCertificateHandler();
        request.disposeCertificateHandlerOnDispose = true;
        return request;
    }
}