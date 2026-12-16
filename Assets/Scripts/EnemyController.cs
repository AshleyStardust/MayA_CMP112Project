using UnityEngine;
using UnityEngine.AI;


public class EnemyController : MonoBehaviour
{
    public GameObject EnemyBulletPrefab;
    public GameObject ShotPrefab;
    public float bulletSpeed;
    
    private Transform player;
    public float minWait;
    public float maxWait;
    private bool isSpawning;
    private NavMeshAgent agent;
    public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;
    private float slowTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        isSpawning = false;

        GameObject playerObj = GameObject.FindWithTag("Player");
        if (playerObj != null)
        {
            player = playerObj.transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null)
        {
            agent.velocity = Vector2.zero;
            return;
        }

        if (isSpawning == false)
        {
            float timer = Random.Range(minWait, maxWait);
            Invoke("shoot", timer);
            isSpawning = true;
        }
    
        agent.SetDestination(player.position);

        if (agent.velocity.sqrMagnitude > 0.01f)
        {
            transform.up = -agent.velocity;
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;

            if (slowTimer <= 0f)
            {
                agent.speed = 1f;
            }
        }

    }

    void shoot()
    {
        if (player == null)
        {
            return;
        }

        GameObject enemyBullet = Instantiate(EnemyBulletPrefab, transform.position, transform.rotation);
        GameObject enemyShot = Instantiate(ShotPrefab, transform.position, transform.rotation);
        Rigidbody2D enemyBulletrb = enemyBullet.GetComponent<Rigidbody2D>();
        
        Vector2 aimDir = (player.position - transform.position).normalized;
        enemyShot.transform.up = aimDir;

        enemyBulletrb.AddForce(aimDir * bulletSpeed, ForceMode2D.Impulse);
        enemyBullet.transform.up = aimDir;

        isSpawning = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("OilSpill"))
        {
            agent.speed = agent.speed * slowMultiplier;
            slowTimer = slowDuration;
        }
    }
}
