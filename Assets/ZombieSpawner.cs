using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ZombieSpawner : MonoBehaviour
{
    public Transform[] spawnPoints;
    public GameObject prefab;

    public Vector2 spawnTimeInterval = new Vector2(0.5f, 2.5f);
    float nextTimeToSpawn;

    void Start()
    {
        nextTimeToSpawn = Random.Range(spawnTimeInterval.x, spawnTimeInterval.y);
    }

    void Update()
    {
        nextTimeToSpawn -= Time.deltaTime;

        if (nextTimeToSpawn <= 0f)
        {
            SpawnZombie();
            nextTimeToSpawn = Random.Range(spawnTimeInterval.x, spawnTimeInterval.y);
        }
    }

    void SpawnZombie()
    {
        if (spawnPoints.Length == 0 || prefab == null)
            return;

        int randomSpawn = Random.Range(0, spawnPoints.Length);

        if (prefab != null)
        {
            Instantiate(prefab, spawnPoints[randomSpawn].position, Quaternion.identity);
        }
    }
}
