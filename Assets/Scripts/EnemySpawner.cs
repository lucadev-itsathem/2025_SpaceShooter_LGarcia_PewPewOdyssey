using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("BasicSpawn")]
    [SerializeField] GameObject enemyPrefab;
    [SerializeField] Transform spawnLineTop;
    [SerializeField] Transform spawnLineBottom;

    [Header("ShooterSpawn")]
    [SerializeField] GameObject enemyShooterPrefab;
    [SerializeField] Transform ShooterTopSpawnLineLeft;
    [SerializeField] Transform ShooterTopSpawnLineRight;
    [SerializeField] Transform ShooterBottomSpawnLineLeft;
    [SerializeField] Transform ShooterBottomSpawnLineRight;

    [Header("MiniBossSpawn")]
    [SerializeField] GameObject enemyMiniBossPrefab;
    [SerializeField] Transform miniBossSpawner;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void StartSpawning(int numberOfEnemies, float spawnDelay, float shooterProbability)
    {
        StartCoroutine(SpawnEnemiesRoutine(numberOfEnemies, spawnDelay, shooterProbability)); 
    }

    public void SpawnMiniBoss()
    {
        Instantiate(enemyMiniBossPrefab, miniBossSpawner.position, Quaternion.identity);
        WaveManager.instance.EnemySpawned();
    }

    IEnumerator SpawnEnemiesRoutine(int enemyNumber, float delay, float shooterProb)
    {
        for (int i = 0; i < enemyNumber; i++)
        {
            bool isShooter = Random.Range(0f, 1f) < shooterProb;

            if (isShooter)
            {
                float t = Random.Range(0f, 1f);
                Vector3 startPosition;

                bool top = (Random.Range(0f, 1f) < 0.5f);
                if (top)
                { startPosition = Vector3.Lerp(ShooterTopSpawnLineLeft.position, ShooterTopSpawnLineRight.position, t); }
                else
                { startPosition = Vector3.Lerp(ShooterBottomSpawnLineLeft.position, ShooterBottomSpawnLineRight.position, t); }

                Instantiate(enemyShooterPrefab, startPosition, Quaternion.identity);
            }

            else
            {
                float t = Random.Range(0f, 1f);
                Vector3 startPosition = Vector3.Lerp(spawnLineTop.position, spawnLineBottom.position, t);

                Instantiate(enemyPrefab, startPosition, Quaternion.identity);
            }

            WaveManager.instance.EnemySpawned();
            yield return new WaitForSeconds(delay);
        }
    }
}
