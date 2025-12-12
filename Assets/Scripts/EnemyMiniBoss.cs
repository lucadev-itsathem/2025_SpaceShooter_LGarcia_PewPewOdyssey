using UnityEngine;
using UnityEngine.SceneManagement;

public class EnemyMiniBoss : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float speed = 1f;
    Vector3 linearVelocityV = Vector3.up;
    Vector3 linearVelocityH = Vector3.left;
    [SerializeField] int scoreValue = 5;
    bool firstCollision = true;
    bool inPosition = false;
    [SerializeField] float targetX = -1.615f;

    [Header("Health")]
    [SerializeField] float health = 3f;

    [Header("Shooting")]
    [SerializeField] GameObject bulletPrefab;
    [SerializeField] float fireRate = 1f;
    float fireTimer;

    [Header("PowerUp")]
    [SerializeField] GameObject powerupPrefab;

    [Header("Sound")]
    [SerializeField] GameObject hitSound;

    // Update is called once per frame
    void Update()
    {
        if (inPosition == false)
        {
            transform.Translate(linearVelocityH * speed * Time.deltaTime);
            if (transform.position.x <= targetX)
            { inPosition = true; }
        }

        else if (inPosition)
        { transform.Translate(linearVelocityV * speed * Time.deltaTime); }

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
            health -= 1;
            Instantiate(hitSound, transform.position, Quaternion.identity);
            if (health <= 0)
            {
                UI.instance.AddScore(scoreValue);
                WaveManager.instance.EnemyDestroyed();
                Instantiate(powerupPrefab, transform.position, Quaternion.identity);
                Destroy(gameObject);
            }
        }

        else if (collision.CompareTag("Boundary"))
        {
            if (firstCollision)
            { firstCollision = false; }
            else
            { linearVelocityV = -linearVelocityV; }
        }
    }

}
