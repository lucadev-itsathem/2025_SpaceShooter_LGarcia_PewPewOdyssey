using UnityEngine;

public class PowerUp : MonoBehaviour
{
    [SerializeField] float speedBonus = 1.1f;
    [SerializeField] float shootDelayBonus = 0.9f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerSpaceShip p = collision.GetComponent<PlayerSpaceShip>();

            p.maxSpeed = speedBonus * p.maxSpeed;
            p.shootDelay = shootDelayBonus * p.shootDelay;
            p.health += 1;

            Destroy(gameObject);
        }
    }
}
