using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    //Game object variables
    public GameObject[] EnemyPrefab = new GameObject[10]; //10 elements in array so that the small enemies spawn more often than the big ones
    private GameObject player;
    public LayerMask blockedLayers; //Alows us to set obstacles as blocked layers in the inspector so that enemies can't spawn there

    //All other spawner-specific variables
    private bool isSpawning;
    public float minWait = 2f;
    public float maxWait = 4f;
    public float minWaitFastest = 0.3f;
    public float maxWaitFastest = 0.8f;
    public float rampUpAmount = 0.05f;
    public float spawnCheckRadius = 1f;
    public int maxSpawnAttempts = 10;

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
            return; //Enmies stop spawning if game has ended, or if one is currently spawning. Ensures that multiple don't spawn at the same time
        }

        float timer = Random.Range(minWait, maxWait); //Amount of time between each spawn
        Invoke("spawnEnemy", timer);
        isSpawning = true;
    }

    void spawnEnemy()
    {
        isSpawning = false;

        Vector2 spawnPos;
        if (!FindSpawn(out spawnPos))
        {
            return; //If all 10 attempts in FindSpawn() were unsuccessful, returns back to Update()
        }

        //Picks a random enemy from the array of enemy prefabs
        int randomEnemy = Random.Range(0, EnemyPrefab.Length); 
        Quaternion randomRotation = Quaternion.Euler(0, 0, Random.Range(0, 360));
        Instantiate(EnemyPrefab[randomEnemy], spawnPos, randomRotation);

        //Reduces the minimum and maximum time between each spawn each time an enemy is spawned, making enemies spawn more frequently the longer the game goes on
        minWait = Mathf.Max(minWait - rampUpAmount, minWaitFastest);
        maxWait = Mathf.Max(maxWait - rampUpAmount, maxWaitFastest);
    }

    //Function for making sure that enemies don't spawn on top of each other or on obstacles
    //Attempts 10 times before returning back to spawnEnemy()
    bool FindSpawn(out Vector2 position) //Out keyword allows function to output the position it found, as well as returning true to finding a suitable spawn location
    {
        for (int i = 0; i < maxSpawnAttempts; i++)
        {
            Vector2 possibleSpawn = new Vector2(Random.Range(-5, 5), Random.Range(-5, 5)); //Picks a random location on the map

            if (Vector2.Distance(possibleSpawn, player.transform.position) < 3f)
            {
                continue; //Restarts the spawn attempt loop if the chosen spawn is too close to the player
            }

            //Returns a successful spawn to spawnEnemy() if all conditions are met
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
