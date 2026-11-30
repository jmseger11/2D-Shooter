using UnityEngine;

public class ManageTargetHealth : MonoBehaviour
{
    public const int TARGET_BOULDER = 0;

    public int health;
    public int type;
    public bool isBlinking = false;
    public float timer;
    public Color previousColor;
    public GameObject explosion;

    private SpriteRenderer spriteRenderer;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            previousColor = spriteRenderer.color;
        }
    }

    private void Start()
    {
        if (type == TARGET_BOULDER) health = 20;
    }

    private void Update()
    {
        if (isBlinking && spriteRenderer != null)
        {
            timer += Time.deltaTime;
            if (timer >= 0.2f)
            {
                isBlinking = false;
                spriteRenderer.color = previousColor;
                timer = 0f;
            }
        }
    }

    public void GotHit(int damage)
    {
        health -= damage;
        if (health <= 0)
        {
            DestroyTarget();
            return;
        }

        if (spriteRenderer != null)
        {
            if (!isBlinking)
            {
                previousColor = spriteRenderer.color;
            }
            spriteRenderer.color = Color.blue;
            timer = 0f;
            isBlinking = true;
        }
    }

    public void DestroyTarget()
    {
        if (explosion != null)
        {
            GameObject exp = Instantiate(explosion, transform.position, Quaternion.identity);
            Destroy(exp, 0.5f);
        }
        Destroy(gameObject);
    }
}