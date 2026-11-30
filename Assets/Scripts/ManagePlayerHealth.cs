using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class ManagePlayerHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private SpriteRenderer shieldRenderer;
    [SerializeField] private AudioClip hitSound;

    [Header("Stats")]
    public float shieldDuration = 20f;
    public float timerForShield;
    public bool startInvincibility;
    public int score;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        score = 0;

        if (scoreText == null)
        {
            GameObject scoreObj = GameObject.Find("scoreUI");
            if (scoreObj != null) scoreText = scoreObj.GetComponent<TMP_Text>();
        }

        if (shieldRenderer == null)
        {
            GameObject shieldObj = GameObject.Find("shield");
            if (shieldObj != null) shieldRenderer = shieldObj.GetComponent<SpriteRenderer>();
        }

        UpdateScoreUI();
        if (shieldRenderer != null) shieldRenderer.enabled = false;
    }

    private void Update()
    {
        if (startInvincibility)
        {
            timerForShield += Time.deltaTime;
            if (timerForShield >= shieldDuration)
            {
                timerForShield = 0f;
                startInvincibility = false;
                if (shieldRenderer != null) shieldRenderer.enabled = false;
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D coll)
    {
        if ((coll.gameObject.CompareTag("target") || coll.gameObject.CompareTag("bullet")) && !startInvincibility)
        {
            Destroy(coll.gameObject);
            DestroyPlayer();
        }
        else if (coll.gameObject.CompareTag("bonus"))
        {
            Destroy(coll.gameObject);
            startInvincibility = true;
            timerForShield = 0f;
            if (shieldRenderer != null) shieldRenderer.enabled = true;
        }
    }

    private void DestroyPlayer()
    {
        if (audioSource != null && hitSound != null)
        {
            AudioSource.PlayClipAtPoint(hitSound, transform.position);
        }

        ManageShooterGame shooterGame = FindFirstObjectByType<ManageShooterGame>();
        if (shooterGame != null)
        {
            shooterGame.EndGame();
        }
        else
        {
            SceneManager.LoadScene("exit");
        }
    }

    public void IncreaseScore()
    {
        score++;
        UpdateScoreUI();
    }

    private void UpdateScoreUI()
    {
        if (scoreText != null)
        {
            scoreText.text = "Score: " + score;
        }
    }
}