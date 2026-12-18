using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] EnemyPrefab = new GameObject[10];
    private GameObject player;
    public LayerMask blockedLayers;

    private bool isSpawning;
    public float minWait = 2f;
    public float maxWait = 4f;
    public float minWaitFastest = 0.3f;
    public float maxWaitFastest = 0.8f;
    public float rampUpAmount = 0.05f;
    public float spawnCheckRadius = 1f;
    public int maxSpawnAttempts = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpawning = false;
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning == true || player == null)
        {
            return;
        }

        float timer = Random.Range(minWait, maxWait);
        Invoke("spawnEnemy", timer);
        isSpawning = true;
    }

    void spawnEnemy()
    {
        isSpawning = false;

        Vector2 spawnPos;
        if (!FindSpawn(out spawnPos))
        {
            return;
        }

        int randomEnemy = Random.Range(0, EnemyPrefab.Length);
        Quaternion randomRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        Instantiate(EnemyPrefab[randomEnemy], spawnPos, randomRotation);

        minWait = Mathf.Max(minWait - rampUpAmount, minWaitFastest);
        maxWait = Mathf.Max(maxWait - rampUpAmount, maxWaitFastest);
    }

    bool FindSpawn(out Vector2 position)
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 possibleSpawn = new Vector2(Random.Range(-5, 5), Random.Range(-5, 5));

            if (Vector2.Distance(possibleSpawn, player.transform.position) < 3f)
            {
                continue;
            }

            if (Physics2D.OverlapCircle(possibleSpawn, spawnCheckRadius, blockedLayers) == null)
            {
                position = possibleSpawn;
                return true;
            }
        }
        position = Vector2.zero;
        return false;
    }
}
