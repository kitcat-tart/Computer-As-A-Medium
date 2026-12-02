using UnityEngine;
using System.Collections;

public class HealthPackSpawner : MonoBehaviour
{
    public GameObject healthPackPrefab;

    public float spawnRangeX = 8f;
    public float spawnRangeY = 4f;

    public float spawnDelay = 15f;

    private GameObject currentHealthPack;

    void Start()
    {
        Debug.Log("SPAWNER STARTED!");
        StartCoroutine(SpawnHealthPack());
    }

    IEnumerator SpawnHealthPack()
    {
        while (true)
        {
            if (currentHealthPack == null)
            {
                float randomX = Random.Range(-spawnRangeX, spawnRangeX);
                float randomY = Random.Range(-spawnRangeY, spawnRangeY);

                Vector3 randomPosition = new Vector3(randomX, randomY, 0);

                currentHealthPack = Instantiate(
                    healthPackPrefab,
                    randomPosition,
                    Quaternion.identity
                );

                Debug.Log("Health pack spawned!");
            }

            yield return new WaitForSeconds(spawnDelay);
        }
    }
}

