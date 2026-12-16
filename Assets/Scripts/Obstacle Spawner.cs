using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("可生成的障碍物")]
    [SerializeField] GameObject[] obstaclePrefabs;
    [Header("障碍物生成器的Trans")]
    [SerializeField] Transform obstacleParent;
    [Header("障碍物随机生成的范围")]
    [SerializeField] float spwanWidth = 4.0f;
    [Header("障碍物生成间隔")]
    [SerializeField] float obstacleSpawnTime = 1.0f;
    [Header("回收障碍物障的距离")]
    [SerializeField] float obstacleRecycleLength = 4.0f;

    private List<GameObject> obstacles = new List<GameObject>();
    private Camera mainCamera;
    private GameObject obstaclePrefab;
    private Vector3 spawnPosition;

    private void Awake()
    {
        mainCamera = Camera.main;
        obstaclePrefab = null;
        spawnPosition = transform.position;
    }

    private void Start()
    {
        StartCoroutine(SpawnObstacleRoutine());
    }

    private void Update()
    {
        RecycleObstacles();
    }

    IEnumerator SpawnObstacleRoutine()
    {
        
        while (true)
        {
            obstaclePrefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            spawnPosition = new Vector3(Random.Range(-spwanWidth, spwanWidth), transform.position.y, transform.position.z);
            yield return new WaitForSeconds(obstacleSpawnTime);
            GameObject obstacle = Instantiate(obstaclePrefab, spawnPosition, Random.rotation, obstacleParent);
            obstacles.Add(obstacle);
        }
    }

    void RecycleObstacles()
    {
        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            GameObject obstacle = obstacles[i];
            if (obstacle == null)
            {
                obstacles.RemoveAt(i);
                continue;
            }

            if (obstacle.transform.position.z <= mainCamera.transform.position.z - obstacleRecycleLength)
            {
                obstacles.RemoveAt(i);
                Destroy(obstacle);
            }
        }
    }
}
