using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawnerWave : MonoBehaviour
{
    [System.Serializable]
    public class Wave
    {
        public GameObject enemyPrefab;
        public int enemyCount;
        public float spawnInterval;
    }
    public List<Wave> waves;
    [SerializeField] private float timeBetweenWave;
    [SerializeField] private Transform[] spawnPoint;
    private int currentWaveIndex = 0;

    private void Start()
    {
        StartCoroutine(SpawnWaves());
    }
    private IEnumerator SpawnWaves()
    {
        while(currentWaveIndex < waves.Count)
        {
            Wave currentWave = waves[currentWaveIndex];
            for (int i = 0; i < currentWave.enemyCount; i++)
            {
                Transform spawnpoint = spawnPoint[Random.Range(0, spawnPoint.Length)];
                GameObject enemyObj = Instantiate(currentWave.enemyPrefab, spawnpoint.position, Quaternion.identity);


                yield return new WaitForSeconds(currentWave.spawnInterval);
            }
            currentWaveIndex++;
            if (currentWaveIndex < waves.Count)
            {
                yield return new WaitForSeconds(timeBetweenWave);
            }
        }
    } 
}
