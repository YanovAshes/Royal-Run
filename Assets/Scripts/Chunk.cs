using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] float[] lanes = { -2.5f, 0.0f, 2.5f };
    [SerializeField] int[] spawnRate = {30, 70};
    private List<int> availableLanes = new List<int> { 0, 1, 2 };


    private void Start()
    {
        SpawnFence();
        SpawnCollectibles();
    }

    private void SpawnFence()
    {
        int laneCount = lanes.Length;
        if (laneCount == 0 || fencePrefab == null) return;



        int maxFences = Mathf.Min(2, laneCount);
        int fenceToSpawn = Random.Range(1, maxFences + 1);
        Vector3 chunkPosition = transform.position;

        for (int i = 0; i < fenceToSpawn; i++)
        {
            int pickup = Random.Range(1, fenceToSpawn);
            availableLanes.RemoveAt(pickup);
            Vector3 spawnPosition = new Vector3(lanes[pickup], chunkPosition.y, chunkPosition.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, transform);
        }
    }

    private void SpawnCollectibles()
    {
        int rate = Random.Range(1, 101);
        if (rate <= spawnRate[0])
        {
            SpawnApple();
        }
        else
        {
            SpawnIcon();
        } 
    }

    private void SpawnApple()
    {
        throw new System.NotImplementedException();
    }

    private void SpawnIcon()
    {
        throw new System.NotImplementedException();
    }
}
