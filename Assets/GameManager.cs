using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private int startingEnemies = 3;
    [SerializeField] private int enemiesPerWave = 2;
    [SerializeField] private float spawnRadius = 15f;

    public int currentWave = 0;
    private int enemiesAlive = 0;
    private float countdown = 2f;

    void Update()
    {
        if (enemiesAlive <= 0)
        {
            countdown -= Time.deltaTime;
            if (countdown <= 0f)
            {
                StartNextWave();
            }
        }
    }

    void StartNextWave()
    {
        currentWave++;
        int enemiesToSpawn = startingEnemies + (currentWave - 1) * enemiesPerWave;
        enemiesAlive = enemiesToSpawn;

        Debug.Log($"=== ВОЛНА {currentWave} === Врагов: {enemiesToSpawn}");

        for (int i = 0; i < enemiesToSpawn; i++)
        {
            // Спавним в случайных точках, чтобы не толпились
            Vector3 randomPos = new Vector3(Random.Range(-spawnRadius, spawnRadius), 1, Random.Range(-spawnRadius, spawnRadius));
            Instantiate(enemyPrefab, randomPos, Quaternion.identity);
        }
        countdown = timeBetweenWaves;
    }

    public void OnEnemyDied()
    {
        enemiesAlive--;
        Debug.Log($"Враг убит! Осталось врагов: {enemiesAlive}");
    }
}