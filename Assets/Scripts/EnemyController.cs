using UnityEngine;
using UnityEngine.AI;


public class EnemyController : MonoBehaviour
{
    public GameObject EnemyBulletPrefab;
    public GameObject ShotPrefab;
    private NavMeshAgent agent;
    private Transform player;
    public Transform firePoint;
    public float minWait;
    public float maxWait;
    private bool isSpawning;
    public float bulletSpeed;
    public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;
    private float slowTimer = 0f;

    private AudioSource source;
    public AudioClip[] bulletSound;
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        agent.updateRotation = false;
        agent.updateUpAxis = false;

        source = GetComponent<AudioSource>();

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

        GameObject enemyBullet = Instantiate(EnemyBulletPrefab, firePoint.position, Quaternion.identity);
        GameObject enemyShot = Instantiate(ShotPrefab, firePoint.position, Quaternion.identity);
        
        Vector2 aimDir = ((Vector2)player.position - (Vector2)firePoint.position).normalized;
        enemyShot.transform.up = aimDir;
        enemyBullet.transform.up = aimDir;

        Rigidbody2D enemyBulletrb = enemyBullet.GetComponent<Rigidbody2D>();
        enemyBulletrb.AddForce(aimDir * bulletSpeed, ForceMode2D.Impulse);
        enemyBullet.transform.up = aimDir;

        AudioClip clip = bulletSound[Random.Range(0, bulletSound.Length)];
        source.clip = clip;
        source.PlayOneShot(clip, 0.5f);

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
