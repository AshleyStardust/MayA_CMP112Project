using UnityEngine;

//Simple script to allow us to assign different damage numbers to different enemy types

public class EnemyBullet : MonoBehaviour
{
    public int damage = 1;
    public float lifeTime = 3f;

    void Start()
    {
        Destroy(gameObject, lifeTime); //Ensures that bullet prefabs don't exist forever after leaving the screen
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Destroy(gameObject); //Bullets are destroyed on collision with anything
    }
}
