using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyBullet : MonoBehaviour
{
    public float lifeTime = 3f;
    public GameObject[] ExplosionPrefab = new GameObject[10];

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
        if (other.gameObject.CompareTag("Player"))
        {
            int randomExplosion = Random.Range(0, ExplosionPrefab.Length);
            Destroy(other.gameObject);
            Instantiate(ExplosionPrefab[randomExplosion], transform.position, transform.rotation);
            Scene thisScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(thisScene.name);
        }
    }
}
