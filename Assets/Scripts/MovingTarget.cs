using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MovingTarget : MonoBehaviour
{
    [SerializeField] private float fallSpeed = 10f;

    private Rigidbody2D rb;
    private ManageShooterGame gameManager;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        gameManager = FindFirstObjectByType<ManageShooterGame>();
        ApplyFallVelocity();
    }

    private void FixedUpdate()
    {
        ApplyFallVelocity();
    }

    private void ApplyFallVelocity()
    {
        if (rb == null) return;

        float speedMultiplier = gameManager != null ? gameManager.EnemySpeedMultiplier : 1f;
        rb.linearVelocity = Vector2.down * (fallSpeed * speedMultiplier);
    }
}