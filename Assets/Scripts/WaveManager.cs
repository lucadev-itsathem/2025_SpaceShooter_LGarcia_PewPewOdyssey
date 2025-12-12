using JetBrains.Annotations;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WaveManager : MonoBehaviour
{
    public static WaveManager instance;

    [Header("Spawner & UI")]
    [SerializeField] EnemySpawner spawner;
    [SerializeField] TMP_Text roundText;

    [Header("Waves")]
    [SerializeField] int startingEnemies = 5;
    [SerializeField] float startingDelay = 1f;
    [SerializeField] float shooterProbability = 0.0f;
    [SerializeField] float delayReductionPerWave = 0.05f;
    [SerializeField] float enemiesIncrementPerWave = 0.5f;
    [SerializeField] float shooterProbIncrementPerWave = 0.05f;
    [SerializeField] int scoreToMiniBoss = 45;

    private int currentWave = 0;
    public int enemiesAlive = 0;
    private int lastMiniBoss = 0;

    private void Awake()
    {
        instance = this;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(StartNextWaveRoutine());
    }

    public void EnemySpawned()
    { enemiesAlive++; }

    public void EnemyDestroyed()
    { enemiesAlive--; }



    IEnumerator StartNextWaveRoutine()
    {
        while (true)
        {
            currentWave++;

            roundText.text = "ROUND " + currentWave;
            roundText.gameObject.SetActive(true);
            yield return new WaitForSeconds(1.5f); 
            roundText.gameObject.SetActive(false);

            int enemiesThisWave = startingEnemies + (int)(enemiesIncrementPerWave * (currentWave - 1));
            float delayThisWave = Mathf.Max(0.1f, startingDelay - delayReductionPerWave * (currentWave - 1));
            float shooterProbThisWave = Mathf.Min(0.4f, shooterProbability + shooterProbIncrementPerWave * (currentWave - 1));

            if (UI.instance.score - lastMiniBoss >= scoreToMiniBoss)
            {
                spawner.SpawnMiniBoss();
                lastMiniBoss += scoreToMiniBoss;
            }

            spawner.StartSpawning(enemiesThisWave, delayThisWave, shooterProbThisWave);

            while (enemiesAlive > 0)
            {
                yield return null;
            }

            yield return new WaitForSeconds(2f);
        }
    }
}
