using UnityEngine;

public class PickUpSpawner : MonoBehaviour
{
    public GameObject[] ObjectPrefab = new GameObject[3];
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
                Invoke("spawnObject", timer);
                isSpawning = true;
            }
        }
    }

    void spawnObject()
    {
        int randomObject = Random.Range(0, ObjectPrefab.Length);
        Vector2 randomPos = new Vector2(Random.Range(-5, 5), Random.Range(-5, 5));
        
        Instantiate(ObjectPrefab[randomObject], randomPos, Quaternion.identity);
        isSpawning = false;
    }
}
