using UnityEngine;

public class DaSpawner : MonoBehaviour
{
    public GameObject daPrefab;      // kéo prefab "Đá" vào đây
    public float spawnInterval = 1.5f; // bao nhiêu giây spawn 1 lần
    public float minX = -8f;         // giới hạn trái màn hình
    public float maxX = 8f;          // giới hạn phải màn hình
    public float spawnY = 6f;        // độ cao spawn (trên màn hình)

    private float timer;

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            SpawnDa();
        }
    }

    void SpawnDa()
    {
        float randomX = Random.Range(minX, maxX);
        Vector3 spawnPos = new Vector3(randomX, spawnY, 0f);
        Instantiate(daPrefab, spawnPos, Quaternion.identity);
    }
}