using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private GameObject npc1;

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
            timer = 0f;
            SpawnNPC(npc1);
        }
    }

    private void SpawnNPC(GameObject typeOfNPC)
    {
        float range = Random.Range(-10f, 10f);
        Vector3 newPosition = new Vector3(playerTransform.position.x + range, transform.position.y, 0f);
        GameObject newNPC = Instantiate(typeOfNPC, newPosition, Quaternion.Euler(0f, 0f, 180f));
        newNPC.name = "npc1";
    }
}