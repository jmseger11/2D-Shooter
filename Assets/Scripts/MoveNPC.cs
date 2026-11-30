using UnityEngine;

public class MoveNPC : MonoBehaviour
{
    [SerializeField] private GameObject bullet;
    public float direction = 1.0f;
    public float timer;

    public bool startShootingTimer = false;
    public bool canShoot = true;
    public float shootingTimer;

    private Transform playerTransform;
    private ManageShooterGame gameManager;

    private void Start()
    {
        GameObject player = GameObject.Find("player");
        if (player != null) playerTransform = player.transform;

        gameManager = FindFirstObjectByType<ManageShooterGame>();
    }

    private void Update()
    {
        if (startShootingTimer)
        {
            shootingTimer += Time.deltaTime;
            if (shootingTimer >= 0.5f)
            {
                startShootingTimer = false;
                canShoot = true;
                shootingTimer = 0f;
            }
        }

        float speedMultiplier = gameManager != null ? gameManager.EnemySpeedMultiplier : 1f;

        timer += Time.deltaTime;
        transform.Translate(Vector3.left * direction * Time.deltaTime * 2f * speedMultiplier);
        if (timer >= 2f)
        {
            direction *= -1f;
            timer = 0f;
        }

        DetectPlayer();
    }

    private void DetectPlayer()
    {
        if (playerTransform == null) return;

        float playerXPosition = playerTransform.position.x;
        if (transform.position.x < (playerXPosition + 1f) && transform.position.x > (playerXPosition - 1f))
        {
            Shoot();
        }
    }

    private void Shoot()
    {
        if (canShoot && bullet != null)
        {
            GameObject b = Instantiate(bullet, transform.position + transform.up * 1.5f, Quaternion.identity);
            if (b.TryGetComponent(out Rigidbody2D rb))
            {
                rb.AddForce(Vector3.down * 1000f);
            }

            canShoot = false;
            startShootingTimer = true;
        }
    }
}