using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D rb;
    public GameObject PlayerBulletPrefab;
    public GameObject BigBulletPrefab;
    public GameObject ShotPrefab;
    public GameObject bulletImage;
    public GameObject[] ExplosionPrefab = new GameObject[9];
    public Transform body;
    public Transform gun;
    public Transform firePoint;
    public GameObject gameOverPanel;

    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;

    private AudioSource source;
    public AudioClip[] bulletSound;
    public AudioClip powerUpSound;

    public Vector2 movement;
    public float moveSpeed = 3f;
    public float bulletSpeed = 10f;
    public float slowMultiplier = 0.5f;
    public float slowDuration = 3f;
    public float powerUpDuration = 10f;
    private float timer = 0f;
    public float fastMultiplier = 2f;
    public int BigBulletAmmo = 0;
    private int maxHealth = 5;
    private int currentHealth;
    private int score = 0;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        source = GetComponent<AudioSource>();
        currentHealth = maxHealth;
        bulletImage.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI();
        ammoText.gameObject.SetActive(BigBulletAmmo > 0);
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement.Normalize();
        rb.linearVelocity = movement * moveSpeed;

        if (movement != Vector2.zero)
        {
            body.up = -movement;
        }

        Vector2 cursor = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aimDirection = (cursor - (Vector2)gun.position).normalized;
        gun.up = -aimDirection;

        if (Input.GetMouseButtonDown(0))
        {
            AudioClip clip = bulletSound[Random.Range(0, bulletSound.Length)];
            source.clip = clip;
            source.PlayOneShot(clip, 1.0f);
            Shoot(aimDirection);
        }

        if (timer > 0f)
        {
            timer -= Time.deltaTime;

            if(timer <= 0f)
            {
                moveSpeed = 3f;
            }
        }

        if (BigBulletAmmo <= 0)
        {
            bulletImage.SetActive(false);
        }

        if (currentHealth <= 0)
        { 
            int randomExplosion = Random.Range(0, ExplosionPrefab.Length);
            Destroy(gameObject);
            Instantiate(ExplosionPrefab[randomExplosion], transform.position, transform.rotation);

            gameOverPanel.SetActive(true);
            finalScoreText.text = "Final Score: " + score;
            Time.timeScale = 0f;
        }
    }

    void Shoot(Vector2 direction)
    {
        GameObject shot = Instantiate(ShotPrefab, firePoint.position, Quaternion.identity);
        shot.transform.up = direction;

        if (BigBulletAmmo > 0)
        {
            GameObject bigBullet = Instantiate(BigBulletPrefab, firePoint.position, Quaternion.identity);
            bigBullet.transform.up = direction;

            Rigidbody2D bigBulletrb = bigBullet.GetComponent<Rigidbody2D>();

            bigBulletrb.AddForce(direction * bulletSpeed, ForceMode2D.Impulse);

            BigBulletAmmo -= 1;
        }

        else
        {
            GameObject bullet = Instantiate(PlayerBulletPrefab, firePoint.position, Quaternion.identity);
            bullet.transform.up = direction;

            Rigidbody2D bulletrb = bullet.GetComponent<Rigidbody2D>();

            bulletrb.AddForce(direction * bulletSpeed, ForceMode2D.Impulse);
        }
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("OilSpill"))
        {
            moveSpeed = moveSpeed * slowMultiplier;
            timer = slowDuration;
        }

        if (other.gameObject.CompareTag("SpeedUp"))
        {
            Destroy(other.gameObject);
            if (moveSpeed == 3f)
            {
                moveSpeed = moveSpeed * fastMultiplier;
            }

            timer = powerUpDuration;
            source.PlayOneShot(powerUpSound, 0.75f);
            source.pitch = 1f;
        }
        
        if (other.gameObject.CompareTag("BulletUp"))
        {
            Destroy(other.gameObject);
            bulletImage.SetActive(true);
            BigBulletAmmo += 10;
            source.PlayOneShot(powerUpSound, 0.75f);
            source.pitch = 1f;
        }

        if (other.gameObject.CompareTag("HealthUp"))
        {
            Destroy(other.gameObject);
            maxHealth += 1;
            source.PlayOneShot(powerUpSound, 0.75f);
            source.pitch = 1f;
        }

        if (other.gameObject.CompareTag("Heal"))
        {
            Destroy(other.gameObject);
            if (currentHealth < maxHealth)
            {
                currentHealth += 1;
            }
            source.PlayOneShot(powerUpSound, 0.75f);
            source.pitch = 1f;
        }
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("EnemyBullet"))
        {
            EnemyBullet bullet = other.gameObject.GetComponent<EnemyBullet>();
            int damage = bullet.damage;

            Destroy(other.gameObject);
            currentHealth -= damage;
        }
    }

    public void AddScore(int amount)
    {
        score += amount;
    }

    void UpdateUI()
    {
        healthText.text = + currentHealth + " / " + maxHealth;
        ammoText.text = BigBulletAmmo.ToString();
        scoreText.text = "Score: " + score;
    }
}
