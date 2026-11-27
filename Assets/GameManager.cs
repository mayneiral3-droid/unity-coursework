using UnityEngine;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private float spawnRate = 3f;

    [SerializeField] private float spawnRadius = 15f;
    private float nextSpawnTime = 0f;
    private void Update()
    {

        if(Time.time >= nextSpawnTime)
        {
            SpawnEnemy();
            nextSpawnTime = Time.time+ spawnRate;


        }

    }
    void SpawnEnemy()
    {
        Vector3 randomPos = new Vector3(Random.Range(-spawnRadius, spawnRadius), 1, Random.Range(-spawnRadius, spawnRadius));
         Instantiate(enemyPrefab, randomPos, Quaternion.identity);
       
       

    }

    }
