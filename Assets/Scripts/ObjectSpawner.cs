using UnityEngine;

//Script is largely similar to the enemy spawner.
//It picks an object at random from an array and spawns it at a random location on the map
//spawnObject() and FindSpawn() ensure that the objects don't spawn on obstacles

public class PickUpSpawner : MonoBehaviour
{
    //Game object variables
    public GameObject[] ObjectPrefab = new GameObject[3];
    private GameObject player;
    public LayerMask blockedLayers;

    //All other spawner-specific variables
    private bool isSpawning;
    public float minWait;
    public float maxWait;
    public float spawnCheckRadius = 0.5f;
    public int maxSpawnAttempts = 10;
    
    void Start()
    {
        isSpawning = false;
        player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        if (isSpawning == true || player == null)
        {
            return; //Objects stop spawning when game is over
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
