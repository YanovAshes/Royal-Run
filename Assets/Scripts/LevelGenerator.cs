using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] float chunkLength = 10.0f;
    [SerializeField] float moveSpeed = 18.0f;
    // [SerializeField] GameObject[] chunks;

    [SerializeField] List<GameObject> chunks = new List<GameObject>();

    private Camera mainCamera;

    private void Awake()
    {
        mainCamera = Camera.main;
    }

    private void Start()
    {
        SpawnStartingChunks();

    }

    private void Update()
    {
        MoveChunks();
    }

    private void SpawnStartingChunks()
    {
        for (int i = 0; i < startingChunksAmount; i++)
        {
            SpwanChunk();
        }
    }

    private void SpwanChunk()
    {
        float spawnPositionZ = CalcuateSpawnPosition();
        Vector3 chunkSpawnPos = new Vector3(this.transform.position.x, this.transform.position.y, spawnPositionZ);
        GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);
        chunks.Add(newChunk);
    }

    float CalcuateSpawnPosition()
    {
        float spawnPositionZ;

        if (chunks.Count == 0)
        {
            spawnPositionZ = this.transform.position.z;
        }
        else
        {
            spawnPositionZ = chunks[chunks.Count - 1].transform.position.z + chunkLength;
        }

        return spawnPositionZ;
    }

    private void MoveChunks()
    {
        for (int i = chunks.Count - 1; i >= 0; i--)
        {
            GameObject chunk = chunks[i];
            chunk.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));

            if (chunk.transform.position.z <= mainCamera.transform.position.z - chunkLength)
            {
                chunks.RemoveAt(i);
                Destroy(chunk);
                SpwanChunk();
            }
        }
    }
}
