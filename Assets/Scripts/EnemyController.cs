using UnityEngine;
using UnityEngine.AI;

public class EnemyController : MonoBehaviour
{
    //Game object variables
    public GameObject EnemyBulletPrefab;
    public GameObject ShotPrefab;
    private NavMeshAgent agent;
    private Transform player;
    public Transform firePoint;

    //Audio variables
    private AudioSource source;
    public AudioClip[] bulletSound;

    //All other enemy-specific variables
    public float minWait;
    public float maxWait;
    private bool isSpawning;
    public float bulletSpeed;
    public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;
    private float slowTimer = 0f;

    void Start()
    {   
        //Enemy movement uses a navmesh surface and navmesh agents to avoid obstacles and move toward player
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

    void Update()
    {
        if (player == null) //Enemies stop moving and shooting when player dies and game ends
        {
            agent.velocity = Vector2.zero;
            return;
        }

        if (isSpawning == false) //This boolean ensures that enemies don't shoot too quickly
        {
            //Enemies shoot at random intervals set between two floats
            float timer = Random.Range(minWait, maxWait);
            Invoke("shoot", timer);

            isSpawning = true;
        }
    
        agent.SetDestination(player.position); //Enemies always move toward player

        if (agent.velocity.sqrMagnitude > 0.01f)
        {
            transform.up = -agent.velocity; //Sets enemy sprites to correct rotation when moving. -velocity because the sprites face down by default
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime; //Timer for oil spill slow duration

            if (slowTimer <= 0f)
            {
                agent.speed = 1f; //Sets move speed back to normal once oil spill slow duration has run out
            }
        }

    }

    void shoot()
    {
        if (player == null)
        {
            return; //Ensuring that enemies stop shooting when game has ended
        }

        //FirePoint used on enemy prefabs to spawn bullet and shot prefabs at correct visual position on tank gun
        GameObject enemyBullet = Instantiate(EnemyBulletPrefab, firePoint.position, Quaternion.identity);
        GameObject enemyShot = Instantiate(ShotPrefab, firePoint.position, Quaternion.identity);
        
        //Enemies always fire toward player and bullet sprites face correct direction. 
        Vector2 aimDir = ((Vector2)player.position - (Vector2)firePoint.position).normalized;
        enemyShot.transform.up = aimDir;
        enemyBullet.transform.up = aimDir;

        Rigidbody2D enemyBulletrb = enemyBullet.GetComponent<Rigidbody2D>();
        enemyBulletrb.AddForce(aimDir * bulletSpeed, ForceMode2D.Impulse);

        AudioClip clip = bulletSound[Random.Range(0, bulletSound.Length)];
        source.clip = clip;
        source.PlayOneShot(clip, 0.75f);

        isSpawning = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("OilSpill"))
        {
            //Halves speed for 3 seconds on collision with oil spill
            agent.speed = agent.speed * slowMultiplier;
            slowTimer = slowDuration;
        }

    }
}
