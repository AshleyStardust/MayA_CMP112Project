using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float lifeTime = 3f;
    public GameObject[] ExplosionPrefab = new GameObject[10];
    public GameObject BarrelPrefab;
    public GameObject OilSpillPrefab;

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
            int randomExplosion = Random.Range(0, ExplosionPrefab.Length);
            Destroy(other.gameObject);
            Instantiate(ExplosionPrefab[randomExplosion], transform.position, transform.rotation);
        }

        if (other.gameObject.CompareTag("Barrel"))
        {
            Destroy(other.gameObject);
            Instantiate(OilSpillPrefab, transform.position, transform.rotation);
        }
    }
}
