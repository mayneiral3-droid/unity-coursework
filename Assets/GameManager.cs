using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float timeBetweenWaves = 5f;
    [SerializeField] private int startingEnemies = 5;

    [SerializeField] private int enemiesPerWave = 2;


    [SerializeField] private float spawnRadius = 15f;
    private int enemiesAlive = 0;

    private int _currentWave = 0;
    private float countdown = 2;
    public int CurrentWave
    {
        get
        {
            return _currentWave;
        }
        set
        {
            if (value > 0)
            {
                _currentWave += value;
            }
        }
    }


    private void Update()
    {

        if (enemiesAlive <= 0)
        {
            countdown -= Time.deltaTime;
            if (countdown <= 0)
            {
                StartNextWave();
            }

        }
        void StartNextWave()
        {
            CurrentWave++;
            int enemiesToSpawn = startingEnemies + (CurrentWave - 1) * enemiesPerWave;
            enemiesAlive += enemiesPerWave;
            Debug.Log($"Волна{CurrentWave}. Врагов:{enemiesToSpawn}");
            for (int i = 0; i < enemiesToSpawn; i++)
            {
                Vector3 randomPos = new Vector3(Random.Range(-spawnRadius, spawnRadius), 1, Random.Range(-spawnRadius, spawnRadius));
                Instantiate(enemyPrefab, randomPos, Quaternion.identity);
            }
            countdown = timeBetweenWaves;


        }
    }
    public void OnEnemyDied()
    {
        enemiesAlive--;
    }
}
   