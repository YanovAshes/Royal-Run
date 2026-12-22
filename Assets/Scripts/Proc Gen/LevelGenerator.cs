using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class LevelGenerator : MonoBehaviour
{
    [SerializeField] CameraController cameraController;
    [SerializeField] GameObject chunkPrefab;
    [SerializeField] Transform chunkParent;
    [SerializeField] int startingChunksAmount = 12;
    [SerializeField] float chunkLength = 10.0f;
    [SerializeField] float moveSpeed = 18.0f;
    [SerializeField] float minSpeed = 2.0f;
    [SerializeField] float maxSpeed = 30.0f;
    [SerializeField] float minGravityZ = -5.0f;
    [SerializeField] float maxGravityZ = -15.0f;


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
        GameObject newChunk = Instantiate(chunkPrefab, chunkSpawnPos, Quaternion.identity, chunkParent);
        Chunk chunk = newChunk.GetComponent<Chunk>();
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
        moveSpeed = Mathf.Clamp(moveSpeed + speed, minSpeed, maxSpeed);

        Physics.gravity = new Vector3(Physics.gravity.x, Physics.gravity.y, Mathf.Clamp(Physics.gravity.z - speed, minGravityZ, maxGravityZ));
        cameraController.ChangeCameraFov(speed);
    }
}
