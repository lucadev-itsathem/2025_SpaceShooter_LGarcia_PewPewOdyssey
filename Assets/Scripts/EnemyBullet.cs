using UnityEngine;

public class EnemyBullet : MonoBehaviour
{
    [SerializeField] float speed = 1.5f;
    [SerializeField] GameObject shotSound;

    void Start()
    {
        Instantiate(shotSound, transform.position, Quaternion.identity);
    }
    void Update()
    {
        transform.Translate(Vector3.left * Time.deltaTime * speed);

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Boundary"))
        {
            Destroy(gameObject);
        }
    }
}
