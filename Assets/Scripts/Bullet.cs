using UnityEngine;

public class Bullet : MonoBehaviour
{
    public GameObject OilSpillPrefab;
    public GameObject ExplosionPrefab;
    public GameObject[] PickUpPrefab = new GameObject[4];

    public int damage = 1;
    public float lifeTime = 3f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, lifeTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        Destroy(gameObject);
        
        if (other.gameObject.CompareTag("Enemy"))
        {
            
            EnemyHealth health = other.gameObject.GetComponentInParent<EnemyHealth>();

            if (health != null)
            {
                health.TakeDamage(damage);
            }
        }

        if (other.gameObject.CompareTag("Barrel"))
        {
            Destroy(other.gameObject);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Instantiate(OilSpillPrefab, transform.position, transform.rotation);
        }

        if (other.gameObject.CompareTag("Crate"))
        {
            Destroy(other.gameObject);
            int randomPickUp = Random.Range(0, PickUpPrefab.Length);
            Instantiate(ExplosionPrefab, transform.position, Quaternion.identity);
            Instantiate(PickUpPrefab[randomPickUp], transform.position, Quaternion.identity);
        }
    }
}
