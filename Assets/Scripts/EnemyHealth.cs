using UnityEngine;
public class EnemyHealth : MonoBehaviour
{
    public int maxHealth = 1;
    private int currentHealth;
    public GameObject[] ExplosionPrefab = new GameObject[10];
    private GameObject player;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindWithTag("Player");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void TakeDamage(int amount)
    {
        currentHealth -= amount;

        if (currentHealth <= 0)
        {
            Destroy(gameObject);
            int randomExplosion = Random.Range(0, ExplosionPrefab.Length);
            Instantiate(ExplosionPrefab[randomExplosion], transform.position, transform.rotation);
            player.GetComponent<PlayerController>().AddScore(1);
        }
    }


}
  
