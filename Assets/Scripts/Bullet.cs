using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public static float globalSpeedMultiplier = 1f;
    public bool hasCountedBonus { get; set; } = false;
    public float speed = 5f;
    public float minPauseSpeed = 1f;
    public float maxPauseSpeed = 8f;
    private float lifeTime = 0f;
    private float elapsedTime = 0f;
    private float passedDistance = 0f;
    private Vector2 moveDirection = Vector2.right;

    public bool IsVisible => !IsOutsideCamera(mainCamera, -0.02f);

    void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SetDirectionToPlayer();
    }

    // Update is called once per frame
    void Update()
    {
        if (IsOutsideCamera(mainCamera) && passedDistance > 0)
        {
            Destroy(gameObject);
            return;
        }

        float step = speed * globalSpeedMultiplier * Time.deltaTime;
        elapsedTime += Time.deltaTime;
        passedDistance += step;
        transform.Translate(moveDirection * step);
    }

    public void SetDirectionToPlayer()
    {
        GameObject player = GameObject.Find("Player");

        if (player != null)
        {
            Vector2 dir = player.transform.position - transform.position;
            if (dir.sqrMagnitude > 0.0001f)
            {
                moveDirection = dir.normalized;
            }
        }
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
        float safeSpeed = Mathf.Max(speed, 1f);
        lifeTime = (25f - passedDistance) / safeSpeed;
    }

    public void SetRandomSpeed(float minSpeed, float maxSpeed)
    {
        SetSpeed(Random.Range(minSpeed, maxSpeed));
    }

    private bool IsOutsideCamera(Camera cam, float margin = 0f)
    {
        if (cam == null || !cam.orthographic) return false;

        Vector2 halfExtents = spriteRenderer != null
            ? (Vector2)spriteRenderer.bounds.extents
            : Vector2.zero;
        Vector2 camPos = cam.transform.position;
        Vector2 pos = transform.position;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float limitX = halfWidth + halfExtents.x + margin;
        float limitY = halfHeight + halfExtents.y + margin;

        return Mathf.Abs(pos.x - camPos.x) > limitX ||
            Mathf.Abs(pos.y - camPos.y) > limitY;
    }
}
