using UnityEngine;

public class Star : MonoBehaviour
{
    [Header("Speed")]
    [SerializeField] float minSpeed = 1f;
    [SerializeField] float maxSpeed = 10f;

    [Header("Scale")]
    [SerializeField] float minScale = 0.01f;
    [SerializeField] float maxScale = 0.1f;

    private float speed;
    private float scale;   
    void Start()
    {
        speed = Random.Range(minSpeed, maxSpeed);

        float scale = Random.Range(minScale, maxScale);
        transform.localScale = new Vector3(scale, scale, 1f);
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);
        
        if (transform.position.x < -3)
        { Destroy(gameObject); }
    }
}
