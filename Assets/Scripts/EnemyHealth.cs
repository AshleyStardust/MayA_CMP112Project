using UnityEngine;
public class EnemyHealth : MonoBehaviour
{
    //Simple script to allow us to assign different health values to different enemy types
    public int maxHealth = 1;
    private int currentHealth;

    public GameObject[] ExplosionPrefab = new GameObject[9];
    private GameObject player;

    void Start()
    {
        currentHealth = maxHealth;
        player = GameObject.FindWithTag("Player");
    }

    void Update()
    {
        
    }

    //Function for taking damage, called from the PlayerBullet script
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
  
