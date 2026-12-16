using UnityEngine;
using UnityEngine.Pool;

public class BulletSpawner : MonoBehaviour
{
    [Header("참조")]
    public GameObject bulletPrefab;
    public GameManager gameManager;
    public Transform player;

    [Header("난이도 (GameModeConfig가 있으면 이 값을 덮어씀")]
    public float spawnInterval = 0.8f;
    public float minInterval = 0.25f;
    public float difficultyRate = 0.005f;
    public Vector2 bulletScaleRange = Vector2.one;
    public Vector2 maxDifficultySpeedRange = new(2f, 7f);

    private Camera mainCamera;
    private SpriteRenderer bulletSpriteRenderer;
    private ObjectPool<Bullet> bulletPool;
    public float maxDifficultyTimer = 0f;   // 최대 난이도로 버틴 시간. 20초가 차면 총알 속도가 랜덤이 됨
    private float timer = 0f;
    private Vector2 bulletHalfExtents;      // 배율 1일 때 총알의 절반 크기

    void Awake()
    {
        mainCamera = Camera.main;

        ApplyModeConfig(gameManager.gameModeConfig);

        // 프리팹은 씬에 없으므로 renderer.bounds 대신 스프라이트 자체 크기를 사용
        bulletSpriteRenderer = bulletPrefab.GetComponent<SpriteRenderer>();
        bulletHalfExtents = (Vector2)bulletSpriteRenderer.bounds.extents * (Vector2)bulletPrefab.transform.localScale;

        // 총알을 Destroy하지 않고 껐다 켜며 재사용해서 GC 부담을 줄임 (모바일에서 중요)
        bulletPool = new ObjectPool<Bullet>(
            createFunc: () => Instantiate(bulletPrefab).GetComponent<Bullet>(),
            actionOnGet: b => b.gameObject.SetActive(true),
            actionOnRelease: b => b.gameObject.SetActive(false),
            actionOnDestroy: b => Destroy(b.gameObject),
            defaultCapacity: 30,
            maxSize: 200);
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameManager.isGameStarted)
            return;

        timer += Time.deltaTime;

        // 시간이 지날수록 생성 간격을 줄임 (게임 오버 후에는 멈춤)
        if (spawnInterval > minInterval && !gameManager.isGameOver)
        {
            spawnInterval -= difficultyRate * Time.deltaTime;
            spawnInterval = Mathf.Max(spawnInterval, minInterval);
        }

        // 최대 난이도에 도달한 뒤 20초까지 시간을 센다
        if (spawnInterval <= minInterval && maxDifficultyTimer < 20f)
        {
            maxDifficultyTimer += Time.deltaTime;
        }

        if (timer >= spawnInterval)
        {
            SpawnBullet();
            timer = 0f;
        }
    }

    private void ApplyModeConfig(GameModeConfig config)
    {
        if (config == null) return;

        spawnInterval = config.spawnInterval;
        minInterval = config.minInterval;
        difficultyRate = config.difficultyRate;
        bulletScaleRange = config.bulletScaleRange;
        maxDifficultySpeedRange = config.maxDifficultySpeedRange;
    }

    private void SpawnBullet()
    {
        // 크기를 먼저 정해야 그 크기의 총알이 화면 밖에 완전히 있는 위치를 계산할 수 있다
        float scale = Random.Range(bulletScaleRange.x, bulletScaleRange.y);
        Vector2 spawnPos = GetSpawnPositionOutsideCamera(mainCamera, bulletHalfExtents * scale);

        Bullet bullet = bulletPool.Get();
        bullet.transform.position = spawnPos;

        float speed = maxDifficultyTimer >= 20f
            ? Random.Range(maxDifficultySpeedRange.x, maxDifficultySpeedRange.y)
            : bullet.DefaultSpeed;
        bullet.Launch(bulletPool, player, scale, speed);
    }

    public void SpawnExtraBullets(int count)
    {
        for (int i = 0; i < count; i++)
        {
            SpawnBullet();
        }
    }

    private Vector2 GetSpawnPositionOutsideCamera(Camera cam, Vector2 bulletExtents)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float x = 0f;
        float y = 0f;
        Vector2 camPos = cam.transform.position;

        int side = gameManager.isGameOver ? 2 : Random.Range(0, 4);

        switch (side)
        {
            case 0:
                x = Random.Range(camPos.x - halfWidth, camPos.x + halfWidth);
                y = camPos.y + halfHeight + bulletExtents.y;
                break;
            case 1:
                x = Random.Range(camPos.x - halfWidth, camPos.x + halfWidth);
                y = camPos.y - halfHeight - bulletExtents.y;
                break;
            case 2:
                x = camPos.x - halfWidth - bulletExtents.x;
                y = Random.Range(camPos.y - halfHeight, camPos.y + halfHeight);
                break;
            case 3:
                x = camPos.x + halfWidth + bulletExtents.x;
                y = Random.Range(camPos.y - halfHeight, camPos.y + halfHeight);
                break;
        }

        return new Vector2(x, y);
    }
}
