using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public GameManager gameManager;
    public PauseController pauseController;

    // Inspector는 interface 타입 칸을 보여주지 못해서 MonoBehaviour로 받고
    // Awake에서 IPlayerInput으로 변환해 사용한다 (KeyboardInput 또는 TiltInput을 끌어넣기)
    public MonoBehaviour keyboardSource;
    public MonoBehaviour tiltSource;
    public MonoBehaviour joystickSource;
    private IPlayerInput playerInput;

    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 7f;


    void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();

        ApplyControlMode();
    }

    void Update()
    {
        // 일시정지 중에는 움직이지 않음
        if (gameManager != null && pauseController.isPaused) return;

        if (playerInput == null) return;

        Vector2 moveDirection = playerInput.GetMoveDirection();
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

        // 화면 밖으로 나가지 않도록 위치를 제한
        // 스프라이트 크기를 매 프레임 읽으므로 플레이어 크기를 바꿔도 자동으로 맞는다
        Vector3 bottomLeft = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, 0f));
        Vector3 topRight = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, 1f));

        Vector2 halfExtents = spriteRenderer != null
            ? (Vector2)spriteRenderer.bounds.extents
            : Vector2.zero;

        float clampedX = Mathf.Clamp(transform.position.x, bottomLeft.x + halfExtents.x, topRight.x - halfExtents.x);
        float clampedY = Mathf.Clamp(transform.position.y, bottomLeft.y + halfExtents.y, topRight.y - halfExtents.y);

        transform.position = new Vector3(clampedX, clampedY, transform.position.z);
    }

    /// <summary>
    /// 저장된 설정(InputSettings.Mode)에 맞는 입력 장치를 고른다
    /// 시작할 때 한 번, 그리고 설정 화면 에서 조작 방식을 바꿀 때 호출된다
    /// </summary>
    public void ApplyControlMode()
    {
        ControlMode mode = InputSettings.InputMode;

        // 자동: 센서가 있는 모바일 기기면 기울기, 아니면 키보드
        // Application.isMobilePlatform까지 보는 이유는 센서가 달린 노트북을 기울기 모드로 잘못 인식하지 않게 하려는 것
        if (mode == ControlMode.Auto)
        {
            bool useTilt = SystemInfo.supportsAccelerometer && Application.isMobilePlatform;
            mode = useTilt ? ControlMode.Tilt : ControlMode.Keyboard;
        }

        MonoBehaviour source;

        if (mode == ControlMode.Tilt) source = tiltSource;
        else if (mode == ControlMode.Joystick) source = joystickSource;
        else source = keyboardSource;

        playerInput = source as IPlayerInput;

        if (playerInput == null)
            Debug.LogError(this);

        // 조이스틱 터치 영역은 조이스틱 모드일 때만 켠다 (꺼두면 다른 UI 터치를 가로채지 않음)

        if (joystickSource != null)
            joystickSource.gameObject.SetActive(mode == ControlMode.Joystick);
    }
}
