using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    //Game object variables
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

    //UI text variables
    public TextMeshProUGUI healthText;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI finalScoreText;

    //Audio variables
    private AudioSource source;
    public AudioClip[] bulletSound;
    public AudioClip powerUpSound;

    //All other player-specific variables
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
    
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        source = GetComponent<AudioSource>();

        currentHealth = maxHealth; //Player always starts new game at 5/5 health

        //Making sure unrequired UI objects are inactive at game start
        bulletImage.SetActive(false);
        gameOverPanel.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        UpdateUI(); //UI is refreshed every frame so health, score, ammo indicators are always correct
        
        ammoText.gameObject.SetActive(BigBulletAmmo > 0); //Big bullet ammo only appears on UI if player has any number more than 0
        bulletImage.gameObject.SetActive(BigBulletAmmo > 0);

        //Simple code to allow movement with WASD keys
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        movement.Normalize(); //Prevents faster speed during diagonal movement

        rb.linearVelocity = movement * moveSpeed;

        if (movement != Vector2.zero)
        {
            body.up = -movement; //Rotates body sprite to correct position while player is moving. -movement because the sprite faces down by default
        }

        //Allows player to aim gun at mouse cursor position
        Vector2 cursor = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 aimDirection = (cursor - (Vector2)gun.position).normalized;
        gun.up = -aimDirection; //Separate gun child object on player object rotates indepently of the body, toward mouse cursor. -aimDirection because the sprite faces down by default

        if (Input.GetMouseButtonDown(0))
        {
            AudioClip clip = bulletSound[Random.Range(0, bulletSound.Length)];
            source.clip = clip;
            source.PlayOneShot(clip, 1.0f);
            Shoot(aimDirection); //Fire bullet on left click at mouse cursor position
        }

        if (timer > 0f)
        {
            timer -= Time.deltaTime; //Timer for power-up duration and oil spill slow duration

            if(timer <= 0f)
            {
                moveSpeed = 3f; //Sets move speed back to normal once power-up/oil spill runs out
            }
        }

        //Ends game and sets game over panel to active if player reaches 0 health
        if (currentHealth <= 0)
        { 
            int randomExplosion = Random.Range(0, ExplosionPrefab.Length);
            Destroy(gameObject);
            Instantiate(ExplosionPrefab[randomExplosion], transform.position, transform.rotation);

            gameOverPanel.SetActive(true);
            finalScoreText.text = "Final Score: " + score;
            Time.timeScale = 0f; //Freezes game until player clicks play again
        }
    }

    //Code for player to shoot bullets. Called in Update() on left mouse click
    //FirePoint child object on player object used to spawn bullet and shot prefabs at correct visual position on tank gun
    void Shoot(Vector2 direction)
    {
        GameObject shot = Instantiate(ShotPrefab, firePoint.position, Quaternion.identity);
        shot.transform.up = direction;

        //Checks if player has any big ammo from the power-up when shooting to fire the correct bullet
        if (BigBulletAmmo > 0)
        {
            GameObject bigBullet = Instantiate(BigBulletPrefab, firePoint.position, Quaternion.identity);
            bigBullet.transform.up = direction; //Bullet sprites face correct direction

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

    //Code for collisions with poer-ups or oil spills to trigger their effects and play the sound effect
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.CompareTag("OilSpill"))
        {
            //Halves speed for 3 seconds
            moveSpeed = moveSpeed * slowMultiplier;
            timer = slowDuration; //Sets timer to count down from Update()
        }

        if (other.gameObject.CompareTag("SpeedUp"))
        {
            //Doubles speed for 10 seconds
            Destroy(other.gameObject);
            if (moveSpeed == 3f) //Ensures that collecting another speed power-up while already under the effect of one will not further double the player's speed
            {
                moveSpeed = moveSpeed * fastMultiplier; 
            }

            timer = powerUpDuration; //Sets timer to count down from Update()
            source.PlayOneShot(powerUpSound, 0.75f);
        }
        
        if (other.gameObject.CompareTag("BulletUp"))
        {
            //Gives player 10 big bullets that deal more damage, can stack with each other
            Destroy(other.gameObject);
            bulletImage.SetActive(true);
            BigBulletAmmo += 10;
            source.PlayOneShot(powerUpSound, 0.75f);
        }

        if (other.gameObject.CompareTag("HealthUp"))
        {
            //Increases max health by 1
            Destroy(other.gameObject);
            maxHealth += 1;
            source.PlayOneShot(powerUpSound, 0.75f);
        }

        if (other.gameObject.CompareTag("Heal"))
        {
            //Heals 1 point of health, no effect if player is already at max health
            Destroy(other.gameObject);
            if (currentHealth < maxHealth)
            {
                currentHealth += 1;
            }
            source.PlayOneShot(powerUpSound, 0.75f);
        }
    }

    //Player takes damage on collision with enemy bullets, damage value accessed from the EnemyBullet script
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

    //Simple function to increase player's score when an enemy tank is destroyed, called from the EnemyHealth script
    public void AddScore(int amount)
    {
        score += amount;
    }

    //Function for updating health, score, and big ammo text on UI, called from Update()
    void UpdateUI()
    {
        healthText.text = + currentHealth + " / " + maxHealth;
        ammoText.text = BigBulletAmmo.ToString();
        scoreText.text = "Score: " + score;
    }
}
