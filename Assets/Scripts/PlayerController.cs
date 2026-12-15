using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public GameObject PlayerBulletPrefab;
    private SpriteRenderer spriteRenderer;

    public Vector2 movement;
    public float moveSpeed = 3f;
    public float bulletSpeed = 10f;
    public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;
    private float slowTimer = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = rb.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();
        rb.linearVelocity = movement * moveSpeed;

        if (movement != Vector2.zero)
        {
            transform.up = -movement;
        }

        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

        if (slowTimer > 0f)
        {
            slowTimer -= Time.deltaTime;

            if(slowTimer <= 0f)
            {
                moveSpeed = 3f;
            }
        }

    }
    void Shoot()
    {
        GameObject bullet = Instantiate(PlayerBulletPrefab, transform.position, transform.rotation);
        Rigidbody2D bulletrb = bullet.GetComponent<Rigidbody2D>();

        bulletrb.AddForce(-transform.up * bulletSpeed, ForceMode2D.Impulse);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("OilSpill"))
        {
            moveSpeed = moveSpeed * slowMultiplier;
            slowTimer = slowDuration;
        }
    }
}
