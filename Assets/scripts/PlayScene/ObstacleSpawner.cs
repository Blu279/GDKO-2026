using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject normalObstaclePrefab;
    public GameObject pointObstaclePrefab;

    [Header("Refs")]
    public PlayerStats player;
    public DifficultyManager difficulty;

    [Header("Spawn Position")]
    public float minY;
    public float maxY;
    public int laneCount;

    float spawnTimer;
    
    void Start()
    {
        if (difficulty == null)
            difficulty = FindAnyObjectByType<DifficultyManager>();

        if (player == null)
            player = FindAnyObjectByType<PlayerStats>();
    }

    void Update()
    {
        if (difficulty == null) return;

        spawnTimer += Time.deltaTime;

        float interval = difficulty.GetSpawnInterval();

        if (spawnTimer >= interval)
        {
            SpawnObstacle();
            spawnTimer = 0f;
        }
    }

    void SpawnObstacle()
    {
        var tier = difficulty.CurrentTier;

        // random loại obstacle
        float speedMul = tier.speedMultiplier;
        
        GameObject prefab =
            Random.value < tier.pointObstacleChance
            ? pointObstaclePrefab
            : normalObstaclePrefab;

        var obs = Instantiate(prefab, GetRandomSpawnPos(), Quaternion.identity);

        if (obs.TryGetComponent(out ObstacleBase obstacle))
        {
            obstacle.SetSpeedMultiplier(speedMul);
        }

        if (obs.TryGetComponent(out PointObstacle pointObs))
        {
            pointObs.Generate(player);
        }
        }

    Vector3 GetRandomSpawnPos()
    {
        int lane;
        int lastLane = -1;
        do
        {
            lane = Random.Range(0, laneCount);
        }
        while (lane == lastLane);

        lastLane = lane;

        float step = (maxY - minY) / (laneCount - 1);
        float y = minY + step * lane;

        return new Vector3(transform.position.x, y, 0);
        }
}

