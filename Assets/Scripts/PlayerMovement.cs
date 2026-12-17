using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public GameManager gameManager;
    public PauseController pauseController;

    // Inspector는 interface 타입 칸을 보여주지 못해서 MonoBehaviour로 받고
    // Awake에서 IPlayerInput으로 변환해 사용한다 (KeyboardInput 또는 TiltInput을 끌어넣기)
    public MonoBehaviour keyboardSource;
    public MonoBehaviour tiltSource;
    private IPlayerInput playerInput;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 7f;


    void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerInput = keyboardSource as IPlayerInput;
        bool useTilt = SystemInfo.supportsAccelerometer && Application.isMobilePlatform;
        playerInput = (useTilt ? tiltSource : keyboardSource) as IPlayerInput;

        if (playerInput == null)
            Debug.LogError(this);
    }

    void Update()
    {
        // 일시정지 중에는 움직이지 않음
        if (gameManager != null && pauseController.isPaused) return;

        if (playerInput == null) return;

        Vector2 moveDirection = playerInput.GetMoveDirection();
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

        // 화면 밖으로 나가지 않도록 위치를 제한
        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 topRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 1f));

        Vector2 halfExtents = spriteRenderer != null
            ? (Vector2)spriteRenderer.bounds.extents
            : Vector2.zero;

        float clampedX = Mathf.Clamp(transform.position.x, bottomLeft.x + halfExtents.x, topRight.x - halfExtents.x);
        float clampedY = Mathf.Clamp(transform.position.y, bottomLeft.y + halfExtents.y, topRight.y - halfExtents.y);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }
}
