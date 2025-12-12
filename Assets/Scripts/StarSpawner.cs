using UnityEngine;

public class StarSpawner : MonoBehaviour
{
    [SerializeField] GameObject starPrefab;
    [SerializeField] float spawnInterval = 0.1f;
    [SerializeField] Transform topSpawner;
    [SerializeField] Transform bottomSpawner;

    void Start()
    {
        InvokeRepeating("spawnStar", 0f, spawnInterval);
    }

    // Update is called once per frame
    void spawnStar()
    {
        float t = Random.Range(0f, 1f);
        Vector3 startPosition = Vector3.Lerp(topSpawner.position, bottomSpawner.position, t);

        Instantiate(starPrefab, startPosition, Quaternion.identity);
    }
}
