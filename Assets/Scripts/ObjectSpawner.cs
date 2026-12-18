using UnityEngine;
public class PickUpSpawner : MonoBehaviour
{
    public GameObject[] ObjectPrefab = new GameObject[3];
    private GameObject player;
    public LayerMask blockedLayers;

    private bool isSpawning;
    public float minWait;
    public float maxWait;
    public float spawnCheckRadius = 0.5f;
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
        Invoke("spawnObject", timer);
        isSpawning = true;     
    }

    void spawnObject()
    {
        isSpawning = false;

        Vector2 spawnPos;
        if (!FindSpawn(out spawnPos))
        {
            return;
        }

        int randomObject = Random.Range(0, ObjectPrefab.Length);
        Instantiate(ObjectPrefab[randomObject], spawnPos, Quaternion.identity);
    }

    bool FindSpawn(out Vector2 position)
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 possibleSpawn = new Vector2(Random.Range(-5, 5), Random.Range(-5, 5));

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
