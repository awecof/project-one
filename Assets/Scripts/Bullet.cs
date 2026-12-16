using UnityEngine;
using UnityEngine.Pool;

public class Bullet : MonoBehaviour
{
    // 콤보 배속. 모든 총알이 공유하므로 static
    // 씬을 다시 불러와도 값이 남기 때문에 ComboManager.Awake에서 1로 초기화한다
    public static float globalSpeedMultiplier = 1f;

    public bool hasCountedBonus { get; set; } = false;  // 재개 보너스로 이미 센 총알인지
    public float speed = 5f;
    public float minPauseSpeed = 1f;    // 일시정지 시 랜덤 속도 범위
    public float maxPauseSpeed = 8f;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;
    private IObjectPool<Bullet> pool;
    private Vector3 baseScale;
    private float defaultSpeed;
    private float passedDistance = 0f;
    private Vector2 moveDirection = Vector2.right;
    private bool released = false;

    public float DefaultSpeed => defaultSpeed;

    public bool IsVisible => !IsOutsideCamera(mainCamera, -0.02f);

    void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        defaultSpeed = speed;
    }

    // Update is called once per frame
    void Update()
    {
        // passedDistance > 0 조건: 생성 직후 첫 프레임에 화면 밖이라고 바로 반환되는 것을 방지
        if (IsOutsideCamera(mainCamera) && passedDistance > 0)
        {
            Release();
            return;
        }

        float step = speed * globalSpeedMultiplier * Time.deltaTime;
        passedDistance += step;
        transform.Translate(moveDirection * step);
    }

    public void Launch(IObjectPool<Bullet> ownerPool, Transform target, float scaleMultiplier, float newSpeed)
    {
        pool = ownerPool;
        released = false;
        hasCountedBonus = false;
        passedDistance = 0f;
        speed = newSpeed;
        transform.localScale = baseScale * scaleMultiplier;

        // 플레이어가 죽어서 비활성화된 상태면 방향을 정하지 않고 오른쪽으로 날아간다
        moveDirection = Vector2.right;

        if (target != null && target.gameObject.activeInHierarchy)
        {
            Vector2 dir = target.position - transform.position;

            if (dir.sqrMagnitude > 0.0001f)
                moveDirection = dir.normalized;
        }
    }

    /// <summary>
    /// 풀로 돌려보낸다. 풀이 없으면(테스트용 직접 배치) 그냥 파괴한다
    /// </summary>
    public void Release()
    {
        if (released) return;

        released = true;

        if (pool != null) pool.Release(this);
        else Destroy(gameObject);
    }

    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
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
