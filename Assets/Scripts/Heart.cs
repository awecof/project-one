using UnityEngine;

/// <summary>
/// 체력 회복 아이템
/// 먹지 못하면 lifeTime 뒤에 사라진다
/// </summary>
public class Heart : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    private float lifeTime = 5f;
    private float rotationSpeed = -10f;
    private float elapsed;
    private Color originalColor;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    void Start()
    {
        // Destroy의 지연 시간은 게임 시간 기준이라 일시정지 중에는 흐르지 않음
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.Rotate(0f, 0f, rotationSpeed * Time.deltaTime);
        elapsed += Time.deltaTime;

        if ((lifeTime - elapsed) < (lifeTime / 2.5f))
        {
            bool faded = Mathf.FloorToInt(elapsed / 0.1f) % 2 == 0;
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, faded ? 0.3f : 1f);
        }
    }
}
