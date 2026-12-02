
using UnityEngine;
using System.Collections;
public class SpawnEnemy : MonoBehaviour
{
    public GameObject enemyPrefab;
    public GameObject endLevel;
    public float spawnRangeX;
    public float spawnRangeY;
    public bool isSpawning = true;
    public Coroutine spawnCoroutine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spawnCoroutine = StartCoroutine(SpawnEnemyNow());
    }
    // Update is called once per frame
    void Update()
    {
    }

    IEnumerator SpawnEnemyNow()
    {
        while (isSpawning)
        {
            Spawn();
            yield return new WaitForSeconds(3f);
        }
    }
    void Spawn()
    {
        float randomX = Random.Range(-spawnRangeX, spawnRangeX);
        float randomY = Random.Range(-spawnRangeY, spawnRangeY);
        Vector3 spawnPosition = transform.position + new Vector3(randomX, randomY,
        0f);
        Destroy(Instantiate(enemyPrefab, spawnPosition, Quaternion.identity), 5f);
    }
    public void NoSpawning()
    {
        isSpawning = false;
    }
}
