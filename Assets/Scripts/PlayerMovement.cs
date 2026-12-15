using System.Reflection.Metadata.Ecma335;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public PauseController pauseController;
    public MonoBehaviour keyboardSource;
    public MonoBehaviour tiltSource;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 7f;
    private IPlayerInput playerInput;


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

    // Update is called once per frame
    void Update()
    {
        if (pauseController.isPaused) return;

        Vector2 moveDirection = playerInput.GetMoveDirection();
        transform.Translate(moveDirection * moveSpeed * Time.deltaTime);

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
