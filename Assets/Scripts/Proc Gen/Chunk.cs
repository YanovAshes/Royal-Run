using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;

public class Chunk : MonoBehaviour
{
    [SerializeField] GameObject fencePrefab;
    [SerializeField] GameObject applePrefab;
    [SerializeField] GameObject iconPrefab;
    [SerializeField] float[] lanes = { -2.5f, 0.0f, 2.5f };
    [SerializeField] float chunkLength = 10.0f;
    [SerializeField] int minFence = 0;
    [SerializeField] int maxFence = 2;
    [SerializeField]List<ItemConfig> itemConfigs = new List<ItemConfig>();

    private List<int> availableLanes = new List<int>();

    private void Awake()
    {
        for (int i = 0; i < lanes.Length; i++)
        {
            availableLanes.Add(i);
        }
    }

    void Start()
    {
        SpawnFence();
        SpawnCollectibles();
    }

    private void SpawnFence()
    {
        if (lanes.Length == 0 || fencePrefab == null) return;

        maxFence = Mathf.Min(maxFence, lanes.Length);
        int fenceToSpawn = Random.Range(minFence, maxFence + 1);

        for (int i = 0; i < fenceToSpawn; i++)
        {
            if (availableLanes.Count == 0) break;

            int pickIndex = Random.Range(0, availableLanes.Count);
            int lanesIndex = availableLanes[pickIndex];
            availableLanes.RemoveAt(pickIndex);

            Vector3 spawnPosition = new Vector3(lanes[lanesIndex], transform.position.y, transform.position.z);
            Instantiate(fencePrefab, spawnPosition, Quaternion.identity, this.transform);
        }
    }

    private void SpawnCollectibles()
    {
        ItemConfig item = PickItemConfig();
        if (item == null) return;

        int count = Random.Range(item.minCount, item.maxCount + 1);
        if (count <= 0) return;

        int laneIndex = availableLanes[Random.Range(0, availableLanes.Count)];
        float startOffset = -chunkLength * 0.5f + (chunkLength - (count - 1) * item.spacing) * 0.5f;

        for (int i = 0; i < count; i++)
        {
            float zOffset = startOffset + i * item.spacing;
            Vector3 pos = new Vector3(
                lanes[laneIndex],
                transform.position.y,
                transform.position.z + zOffset
                );
            Instantiate(item.prefab, pos, Quaternion.identity, transform);
        }
    }

    private ItemConfig PickItemConfig()
    {
        int total = 0;
        for (int i = 0; i < itemConfigs.Count; i++)
        {
            total += itemConfigs[i].weight;
        }

        if (total <= 0) return null;

        int roll = Random.Range(0, total);
        int acc = 0;
        for(int i = 0;  i< itemConfigs.Count; i++)
        {
            acc += itemConfigs[i].weight;
            if (acc > roll) return itemConfigs[i];
        }

        return null;
    }
}
