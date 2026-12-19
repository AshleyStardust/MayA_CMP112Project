using UnityEngine;

public class Bullet : MonoBehaviour
{
    //Game object variables
    public GameObject OilSpillPrefab;
    public GameObject ExplosionPrefab;
    public GameObject[] PickUpPrefab = new GameObject[4];

    //Bullet-specific variables
    public int damage = 1;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime); //Ensures bullets don't exist forever after leaving the screen
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject); //Bullets are destroyed on collision with anything
        
        //Deals correct damage to enemies on collision, using TakeDamage() from the EnemyHealth script
        if (other.gameObject.CompareTag("Enemy"))
        {
            
            EnemyHealth health = other.gameObject.GetComponentInParent<EnemyHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }

        //Destroys barrel and spawns an oil spill at the same location
        if (other.gameObject.CompareTag("Barrel"))
        {
            Destroy(other.gameObject);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Instantiate(OilSpillPrefab, transform.position, transform.rotation);
        }

        //Destroys crate and spawns a random power-up at the same location
        if (other.gameObject.CompareTag("Crate"))
        {
            Destroy(other.gameObject);
            int randomPickUp = Random.Range(0, PickUpPrefab.Length);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Instantiate(PickUpPrefab[randomPickUp], transform.position, Quaternion.identity);
        }
    }
}
