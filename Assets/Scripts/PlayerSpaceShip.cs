using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public class PlayerSpaceShip : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] public float maxSpeed = 100f;
    [SerializeField] float acceleration = 300f;
    [SerializeField] float friction = 0.1f;

    [Header("Shooting")]
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] public float shootDelay = 1f;
    float shootTimer = 0f;

    [Header("Controls")]
    [SerializeField] InputActionReference move;
    [SerializeField] InputActionReference shoot;

    [Header("Health")]
    [SerializeField] public float health = 3f;
    [SerializeField] public float maxHealth = 3f;

    [Header("Boundary Objects")]
    [SerializeField] Transform leftBoundary;
    [SerializeField] Transform rightBoundary;
    [SerializeField] Transform topBoundary;
    [SerializeField] Transform bottomBoundary;

    [Header("Sound")]
    [SerializeField] GameObject hitSound;


    private void OnEnable()
    {
        move.action.Enable();
        shoot.action.Enable();

        move.action.started += OnMove;
        move.action.performed += OnMove;
        move.action.canceled += OnMove;

        shoot.action.started += OnShoot;
    }

    Vector2 currentVelocity = Vector2.zero;
    const float rawMoveThresholdForBraking = 0.1f;
    void Update()
    {
        shootTimer += Time.deltaTime;

        if (rawMove.magnitude < rawMoveThresholdForBraking)
            { currentVelocity *= friction * Time.deltaTime; }
        currentVelocity += rawMove * acceleration * Time.deltaTime;

        float linearVelocity = currentVelocity.magnitude;
        linearVelocity = Mathf.Clamp(linearVelocity, 0, maxSpeed);
        currentVelocity = currentVelocity.normalized * linearVelocity;

        transform.Translate(currentVelocity * Time.deltaTime);

        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, leftBoundary.position.x + leftBoundary.localScale.x, rightBoundary.position.x - rightBoundary.localScale.x);
        pos.y = Mathf.Clamp(pos.y, bottomBoundary.position.y + bottomBoundary.localScale.y, topBoundary.position.y - topBoundary.localScale.y);
        transform.position = pos;

    }

    private void OnDisable()
    {
        move.action.Disable();
        shoot.action.Disable();

        move.action.started -= OnMove;
        move.action.performed -= OnMove;
        move.action.canceled -= OnMove;

        shoot.action.started -= OnShoot;
    }

    Vector2 rawMove;
    private void OnMove(InputAction.CallbackContext obj)
    {
        rawMove = obj.ReadValue<Vector2>();
    }

    private void OnShoot(InputAction.CallbackContext obj)
    {
        if (shootTimer >= shootDelay)
        {
            Instantiate(projectilePrefab, transform.position, Quaternion.identity);
            shootTimer = 0;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            health -= 1;
            Instantiate(hitSound, transform.position, Quaternion.identity);
            if (health <= 0)
            {

                SceneManager.LoadScene("GameOver");
            }
        }
    }
}
