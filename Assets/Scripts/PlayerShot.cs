using UnityEngine;

public class PlayerShot : MonoBehaviour
{
    [SerializeField] float speed = 1.5f;
    [SerializeField] GameObject shotSound;

    void Start()
    {
        Instantiate(shotSound, transform.position, Quaternion.identity);
    }

    void Update()
    {
        transform.Translate(Vector3.right * Time.deltaTime * speed);
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            Destroy(gameObject);
        }

        if (collision.CompareTag("Boundary"))
        {
            Destroy(gameObject);
        }
    }
}
