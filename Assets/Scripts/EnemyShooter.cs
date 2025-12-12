using UnityEngine;

public class EnemyShooter : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 1.5f;
    Vector3 linearVelocity = Vector3.down;
    [SerializeField] int scoreValue = 1;
    bool firstCollision = true;
    [SerializeField] int numberOfCollisions = 5;

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float fireRate = 1.5f;
    float fireTimer;

    [Header("Sound")]
    [SerializeField] GameObject hitSound;

    private void Awake()
    {
        if (transform.position.y < 0)
        { linearVelocity = -linearVelocity; }
    }
    void Update()
    {
        transform.Translate(linearVelocity * speed * Time.deltaTime);

        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            Shoot();
            fireTimer = 0f;
        }
    }

    void Shoot()
    {
        Instantiate(bulletPrefab, transform.position, Quaternion.identity);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("PlayerShot") || collision.CompareTag("Player"))
        {
            UI.instance.AddScore(scoreValue);
            WaveManager.instance.EnemyDestroyed();
            Instantiate(hitSound, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }

        else if (collision.CompareTag("Boundary"))
        {
            if (firstCollision)
            { firstCollision = false; }
            else
            {
                if (numberOfCollisions > 0)
                {
                    linearVelocity = -linearVelocity;
                    numberOfCollisions -= 1;
                }
                else if (numberOfCollisions <= 0)
                {
                    WaveManager.instance.EnemyDestroyed();
                    Destroy(gameObject);
                }
            }
        }
    }

}
