using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public GameObject PlayerBulletPrefab;
    public Transform body;
    public Transform gun;
    public Transform firePoint;
    public GameObject ShotPrefab;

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
            body.up = -movement;
        }

        Vector2 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aimDir = (mouseWorld - (Vector2)gun.position).normalized;
        gun.up = -aimDir;

        if (Input.GetMouseButtonDown(0))
        {
            Shoot(aimDir);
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
    void Shoot(Vector2 direction)
    {
        
        GameObject shot = Instantiate(ShotPrefab, firePoint.position, Quaternion.identity);
        GameObject bullet = Instantiate(PlayerBulletPrefab, firePoint.position, Quaternion.identity);
        bullet.transform.up = -direction;
        shot.transform.up = direction;

        Rigidbody2D bulletrb = bullet.GetComponent<Rigidbody2D>();

        bulletrb.AddForce(direction * bulletSpeed, ForceMode2D.Impulse);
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
