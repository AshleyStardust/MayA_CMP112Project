using UnityEngine;


public class EnemyController : MonoBehaviour
{
    public GameObject EnemyBulletPrefab;
    public float bulletSpeed;
    public float moveSpeed;
    private Transform player;
    public float minWait;
    public float maxWait;
    private bool isSpawning;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        isSpawning = false;
        player = GameObject.FindWithTag("Player").transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (isSpawning == false)
        {
            if (player != null)
            {
                float timer = Random.Range(minWait, maxWait);
                Invoke("shoot", timer);
                isSpawning = true;
            }
        }
        
        if (player != null)
        {
            Vector2 dir = (player.position - transform.position).normalized;
            transform.Translate(dir * moveSpeed * Time.deltaTime);
        }
    }

    void shoot()
    {
        GameObject enemyBullet = Instantiate(EnemyBulletPrefab, transform.position, transform.rotation);
        Rigidbody2D enemyBulletrb = enemyBullet.GetComponent<Rigidbody2D>();

        enemyBulletrb.AddForce(-transform.up * bulletSpeed, ForceMode2D.Impulse);

        isSpawning = false;
    }
}
