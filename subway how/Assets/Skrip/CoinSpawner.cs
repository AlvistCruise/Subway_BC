using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;
    public Transform player;
    public float spawnInterval = 1.5f;
    public float spawnDistance = 20f;

    private float timer;
    private float[] laneX = { -3f, -1f, 2f };

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            SpawnCoin();
            timer = 0f;
        }
    }


    void SpawnCoin()
    {
        {
            int randomLane = Random.Range(0, laneX.Length);
            float y = 4f; // sedikit di atas ground
            Vector3 spawnPos = new Vector3(laneX[randomLane], y, player.position.z + spawnDistance);
            Instantiate(coinPrefab, spawnPos, Quaternion.identity);
        }
    }
}