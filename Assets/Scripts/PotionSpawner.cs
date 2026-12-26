using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotionSpawner : MonoBehaviour
{
    [Header("Potion Settings")]
    public GameObject potionPrefab;

    [Header("Spawn Area")]
    public float spawnRangeX = 10f;
    public float spawnRangeY = 10f;

    [Header("Respawn Settings")]
    public float respawnDelay = 10f;

    private GameObject currentPotion;
    private float nextSpawnTime;

    private void Update()
    {
        if (currentPotion == null && Time.time >= nextSpawnTime)
        {
            SpawnPotion();
        }
    }

    private void SpawnPotion()
    {
        Vector3 spawnPos = new Vector3(
            transform.position.x + Random.Range(-spawnRangeX, spawnRangeX),
            transform.position.y + Random.Range(-spawnRangeY, spawnRangeY),
            0
        );

        currentPotion = Instantiate(potionPrefab, spawnPos, Quaternion.identity);
    }

    public void PotionCollected()
    {
        currentPotion = null;
        nextSpawnTime = Time.time + respawnDelay;
    }
}
