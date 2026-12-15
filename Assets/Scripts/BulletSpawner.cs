using UnityEngine;

public class BulletSpawner : MonoBehaviour
{
    public GameObject bulletPrefab;
    public GameManager gameManager;
    private Camera mainCamera;
    private SpriteRenderer bulletSpriteRenderer;

    public float spawnInterval = 0.8f;
    public float minInterval = 0.25f;
    public float difficultyRate = 0.005f;
    public float maxDifficultyTimer = 0f;
    private float timer = 0f;
    private Vector2 bulletHalfExtents;

    void Awake()
    {
        mainCamera = Camera.main;
        bulletSpriteRenderer = bulletPrefab.GetComponent<SpriteRenderer>();
        bulletHalfExtents = bulletSpriteRenderer.bounds.extents;
    }

    // Update is called once per frame
    void Update()
    {
        if (!gameManager.isGameStarted)
            return;

        timer += Time.deltaTime;

        if (spawnInterval > minInterval && !gameManager.isGameOver)
        {
            spawnInterval -= difficultyRate * Time.deltaTime;
            spawnInterval = Mathf.Max(spawnInterval, minInterval);
        }

        if (spawnInterval <= minInterval && maxDifficultyTimer < 20f)
        {
            maxDifficultyTimer += Time.deltaTime;
        }

        if (timer >= spawnInterval)
        {
            Vector2 spawnPos = GetSpawnPositionOutsideCamera(mainCamera, bulletHalfExtents);
            SpawnBullet(spawnPos);
            timer = 0f;
        }
    }

    private Vector2 GetSpawnPositionOutsideCamera(Camera cam, Vector2 bulletExtents)
    {
        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float x = 0f;
        float y = 0f;
        int side;
        Vector2 camPos = cam.transform.position;

        if (!gameManager.isGameOver)
            side = Random.Range(0, 4);
        else
            side = 2;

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


    private void SpawnBullet(Vector2 spawnPos)
    {
        GameObject newBullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);
        Bullet bulletScript = newBullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            float targetSpeed = maxDifficultyTimer >= 20f
                ? Random.Range(2f, 7f)
                : bulletScript.speed;
            bulletScript.SetSpeed(targetSpeed);
        }
    }

    public void SpawnExtraBullets(int count)
    {
        for (int i = 0; i < count; i++)
        {
            Vector2 pos = GetSpawnPositionOutsideCamera(mainCamera, bulletHalfExtents);
            SpawnBullet(pos);
        }
    }
}
