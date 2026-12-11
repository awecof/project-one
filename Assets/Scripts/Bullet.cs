using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public bool hasCountedBonus { get; set; } = false;
    public float speed = 5f;
    public float minPauseSpeed = 1f;
    public float maxPauseSpeed = 8f;
    private float lifeTime = 0f;
    private float elapsedTime = 0f;
    private float passedDistance = 0f;
    private Vector2 moveDirection = Vector2.right;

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

        elapsedTime += Time.deltaTime;
        passedDistance += speed * Time.deltaTime;
        transform.Translate(moveDirection * speed * Time.deltaTime);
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

    private bool IsOutsideCamera(Camera cam)
    {
        if (cam == null || !cam.orthographic) return false;

        Vector2 halfExtents = spriteRenderer != null
            ? (Vector2)spriteRenderer.bounds.extents
            : Vector2.zero;
        Vector2 camPos = cam.transform.position;
        Vector2 pos = transform.position;

        float halfHeight = cam.orthographicSize;
        float halfWidth = halfHeight * cam.aspect;
        float limitX = halfWidth + halfExtents.x;
        float limitY = halfHeight + halfExtents.y;

        return Mathf.Abs(pos.x - camPos.x) > limitX ||
            Mathf.Abs(pos.y - camPos.y) > limitY;
    }
}
