using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] playerPrefabs;
    public GameObject[] playerProjectiles;
    public GameObject enemyPrefab;
    public float enemySpawnDelay = 3.0f;

    private float xSpawnMin = 13;
    private float xSpawnMax = 16;
    private float zSpawnMin = 6;
    private float zSpawnMax = 9;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SpawnEnemy()
    {
        System.Random rand = new System.Random();

        float xSpawnPos = Random.Range(xSpawnMin, xSpawnMax);
        float zSpawnPos = Random.Range(zSpawnMin, zSpawnMax);

        if (rand.Next(2) == 0)
        {
            xSpawnPos *= -1;
        }
        if (rand.Next(2) == 0)
        {
            zSpawnPos *= -1;
        }

        Vector3 spawnPos = new Vector3(xSpawnPos, enemyPrefab.transform.position.y, zSpawnPos);
        Instantiate(enemyPrefab, spawnPos, enemyPrefab.transform.rotation);
    }
}
