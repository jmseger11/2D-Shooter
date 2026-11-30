using UnityEngine;

public class Bullet : MonoBehaviour
{
    private ManagePlayerHealth playerHealth;

    private void Start()
    {
        Destroy(gameObject, 10f);
        playerHealth = FindFirstObjectByType<ManagePlayerHealth>();
    }

    private void OnCollisionEnter2D(Collision2D coll)
    {
        if (coll.gameObject.CompareTag("target"))
        {
            if (coll.gameObject.TryGetComponent(out ManageTargetHealth targetHealth))
            {
                targetHealth.GotHit(10);
            }

            if (playerHealth != null)
            {
                playerHealth.IncreaseScore();
            }

            Destroy(gameObject);
        }
    }
}