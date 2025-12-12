using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] float speed = 1f;
    Vector3 linearVelocity = Vector3.left;
    [SerializeField] int scoreValue = 1;
    [SerializeField] int numberOfCollisions = 3;
    bool firstCollision = true;
    [SerializeField] GameObject hitSound;

    // Update is called once per frame
    void Update()
    {
        transform.Translate(linearVelocity * speed * Time.deltaTime);
     //   if (transform.position.x < -1.5)
     //       { linearVelocity = Vector3.right; }
     //   if (transform.position.x > 2.5)
     //       { Destroy(gameObject); }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("PlayerShot") || collision.CompareTag("Player"))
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

            else if (firstCollision == false)
            {
                if (numberOfCollisions > 0)
                {
                    linearVelocity = -linearVelocity;
                    Vector3 s = transform.localScale;
                    s.x *= -1;
                    transform.localScale = s;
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
