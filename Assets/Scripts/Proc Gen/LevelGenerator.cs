using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelGenerator : Singleton<LevelGenerator>
{
    [Header("引用")]
    [SerializeField] CameraController cameraController;
    [SerializeField] GameObject[] chunkPrefab;
    [SerializeField] Transform chunkParent;
    [Header("关卡设置")]
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] int chunkPointChunlInterval = 8;
    [SerializeField] GameObject checkpointChunkPrefab;
    [Tooltip("尽量不要改变，除非要改动整个平台")]
    [SerializeField] float chunkLength = 10.0f;
    [SerializeField] float moveSpeed = 18.0f;
    [SerializeField] float minSpeed = 2.0f;
    [SerializeField] float maxSpeed = 20.0f;
    [SerializeField] float minGravityZ = -10.0f;
    [SerializeField] float maxGravityZ = -2.0f;

    // [SerializeField] GameObject[] chunks;

    [SerializeField] List<GameObject> chunks = new List<GameObject>();

    private Camera mainCamera;
    private int chunksSpawned;

    protected override void Awake()
    {
        base.Awake();
        mainCamera = Camera.main;
        chunksSpawned = 0;
    }

    private void Start()
    {
        SpawnStartingChunks();
    }

    private void FixedUpdate()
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
        GameObject chunkToSpawn = ChooseChunkToSpawn();
        GameObject newChunk = Instantiate(chunkToSpawn, chunkSpawnPos, Quaternion.identity, chunkParent);
        Chunk chunk = newChunk.GetComponent<Chunk>();
        chunks.Add(newChunk);

        chunksSpawned++;
    }

    private GameObject ChooseChunkToSpawn()
    {
        GameObject chunkToSpawn;

        if (chunksSpawned % chunkPointChunlInterval == 0 && chunksSpawned != 0)
        {
            chunkToSpawn = checkpointChunkPrefab;
        }
        else
        {
            chunkToSpawn = chunkPrefab[Random.Range(0, chunkPrefab.Length)];
        }

        return chunkToSpawn;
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
            Rigidbody rb = chunk.GetComponent<Rigidbody>();

            if (rb != null)
            {
                rb.MovePosition(rb.position - transform.forward * (moveSpeed * Time.fixedDeltaTime));
            }
            else
            {
                chunk.transform.Translate(-transform.forward * (moveSpeed * Time.deltaTime));
            }

            if (chunk.transform.position.z <= mainCamera.transform.position.z - chunkLength)
            {
                chunks.RemoveAt(i);
                Destroy(chunk);
                SpwanChunk();
            }
        }
    }

    public void ChangeChunkMoveSpeed(float speed)
    {
        float newMoveSpeed = moveSpeed + speed;
        moveSpeed = Mathf.Clamp(newMoveSpeed, minSpeed, maxSpeed);

        Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, Mathf.Clamp(Physics.gravity.z - speed, minGravityZ, maxGravityZ));
        cameraController.ChangeCameraFov(speed);
    }
}
