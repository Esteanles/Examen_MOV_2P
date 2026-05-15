using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public List<GameObject> targetPrefabs; 
    private float spawnRate = 2.0f;
    private float xRange = 4.0f;
    private float ySpawnPos = -2.0f;

    void Start()
    {
        
        StartCoroutine(SpawnTarget());
    }

    IEnumerator SpawnTarget()
    {
        while (GameManager.Instance.isGameActive)
        {
       
            yield return new WaitForSeconds(spawnRate);

          
            int index = Random.Range(0, targetPrefabs.Count);

            Vector3 spawnPos = new Vector3(Random.Range(-xRange, xRange), ySpawnPos, 0);

        
            Instantiate(targetPrefabs[index], spawnPos, targetPrefabs[index].transform.rotation);
        }
    }
}