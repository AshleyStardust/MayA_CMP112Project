using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public GameObject[] EnemyPrefab = new GameObject[10];
    private bool isSpawning;
    public float minWait;
    public float maxWait;
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpawning = false;
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning == false)
        {
            if (player != null)
            {
                float timer = Random.Range(minWait, maxWait);
                Invoke("spawnEnemy", timer);
                isSpawning = true;
            }
        }
    }

    void spawnEnemy()
    {
        int randomEnemy = Random.Range(0, EnemyPrefab.Length);
        Vector2 randomPos = new Vector2(Random.Range(-5, 5), Random.Range(-5, 5));
        Quaternion randomRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        Instantiate(EnemyPrefab[randomEnemy], randomPos, randomRotation);
        isSpawning = false;
    }
}
