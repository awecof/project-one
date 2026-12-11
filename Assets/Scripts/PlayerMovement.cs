using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public GameManager gameManager;
    public PauseController pauseController;
    private Camera mainCamera;
    private SpriteRenderer spriteRenderer;

    public float moveSpeed = 7f;


    void Awake()
    {
        mainCamera = Camera.main;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager != null && pauseController.isPaused)
            return;

        float moveX = 0f;
        float moveY = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) moveX -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) moveX += 1f;
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) moveY += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) moveY -= 1f;
        }

        Vector2 moveDirection = new Vector2(moveX, moveY).normalized;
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
