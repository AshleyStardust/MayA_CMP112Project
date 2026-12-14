using UnityEngine;


public class EnemyController : MonoBehaviour
{
    public GameObject EnemyBulletPrefab;
    public float bulletSpeed = 10f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        GameObject enemyBullet = Instantiate(EnemyBulletPrefab, transform.position, transform.rotation);
        Rigidbody2D enemyBulletrb = enemyBullet.GetComponent<Rigidbody2D>();

        enemyBulletrb.AddForce(-transform.up * bulletSpeed, ForceMode2D.Impulse);
    }
}
