using UnityEngine;

public class SpawnMovingTargets : MonoBehaviour
{
    [SerializeField] private GameObject newObject;
    [SerializeField] private GameObject bonus;

    private float timer;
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
        if (playerTransform == null || gameManager == null) return;

        timer += Time.deltaTime;
        float respawnTime = gameManager.SpawnIntervalSeconds > 0f
            ? gameManager.SpawnIntervalSeconds
            : 5f / Mathf.Max(1f, gameManager.difficulty);

        if (timer >= respawnTime)
        {
            float range = Random.Range(-10f, 10f);
            Vector3 newPosition = new Vector3(playerTransform.position.x + range, transform.position.y, 0f);

            float typeOfObjectSpawn = Random.Range(0f, 100f);
            if (typeOfObjectSpawn >= 50f)
            {
                GameObject t = Instantiate(newObject, newPosition, Quaternion.identity);
                if (t.TryGetComponent(out ManageTargetHealth targetHealth))
                {
                    targetHealth.type = ManageTargetHealth.TARGET_BOULDER;
                }
            }
            else
            {
                Instantiate(bonus, newPosition, Quaternion.identity);
            }

            timer = 0f;
        }
    }
}