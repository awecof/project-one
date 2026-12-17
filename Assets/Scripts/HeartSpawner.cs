using UnityEngine;

/// <summary>
/// 체력이 2 이상인 모드에서 일정 시간마다 하트를 화면 안 무작위 위치에 놓는다
/// 체력이 가득 차 있으면 그 차례는 건너뛴다
/// </summary>
public class HeartSpawner : MonoBehaviour
{
    public GameManager gameManager;
    public PlayerHealth playerHealth;
    public GameObject heartPrefab;

    public Vector2 intervalRange = new Vector2(10f, 15f);   // 다음 하트까지의 시간 범위 (초)
    public float edgeMargin = 1f;   // 화면 가장자리에서 떨어질 거리

    private Camera mainCamera;
    private float timer = 0f;
    private float nextInterval;

    void Awake()
    {
        mainCamera = Camera.main;
        nextInterval = Random.Range(intervalRange.x, intervalRange.y);
    }

    void Update()
    {
        if (!gameManager.isGameStarted || gameManager.isGameOver) return;

        if (heartPrefab == null || playerHealth.MaxHp <= 1) return;

        timer += Time.deltaTime;

        if (timer < nextInterval) return;

        timer = 0f;
        nextInterval = Random.Range(intervalRange.x, intervalRange.y);

        if (playerHealth.CurrentHp >= playerHealth.MaxHp) return;

        SpawnHeart();
    }

    private void SpawnHeart()
    {
        float halfHeight = mainCamera.orthographicSize - edgeMargin;
        float halfWidth = mainCamera.orthographicSize * mainCamera.aspect - edgeMargin;
        Vector2 camPos = mainCamera.transform.position;
        Vector2 pos = new Vector2(
            Random.Range(camPos.x - halfWidth, camPos.x + halfWidth),
            Random.Range(camPos.y - halfHeight, camPos.y + halfHeight));
        Instantiate(heartPrefab, pos, Quaternion.Euler(0f, 0f, Random.Range(0f, 360f)));
    }
}
