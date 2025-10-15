using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public Transform player;
    public float spawnInterval = 2f;
    public float spawnDistance = 20f;

    private float timer;
    private float[] laneX = { -2f, 0f, 2f }; // jalur kiri, tengah, kanan

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnObstacle();
            timer = 0f;
        }
    }
    void SpawnObstacle()
    {
        int randomLane = Random.Range(0, laneX.Length);
        Vector3 spawnPos = new Vector3(laneX[randomLane], 0.5f, player.position.z + spawnDistance);
        Instantiate(obstaclePrefab, spawnPos, Quaternion.identity);
    }
}