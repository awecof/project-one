using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 화면을 터치한 자리에 조이스틱이 나타나는 "플로팅 조이스틱"
/// 화면 전체를 덮는 투명한 UI Image에 붙여서 쓴다
/// </summary>
public class VirtualJoystickInput : MonoBehaviour, IPlayerInput,
    IPointerDownHandler, IDragHandler, IPointerUpHandler
{
    public RectTransform background;    // 터치한 자리에 나타나는 바탕 원
    public RectTransform handle;        // 바탕 안에서 움직이는 손잡이
    public float radius = 100f;         // 손잡이가 움직일 수 있는 최대 거리 (캔버스 단위, 바탕 반지름과 맞추기)

    [Range(0f, 0.5f)]
    public float deadZone = 0.1f;       // 손잡이를 반지름의 이 비율보다 적게 움직이면 입력 없음으로 취급

    private RectTransform area;         // 터치를 받는 영역 (이 오브젝트)
    private Vector2 direction = Vector2.zero;
    private bool isHolding = false;
    private int activePointerId;        // 멀티터치일 때 처음 누른 손가락만 따라가기 위한 번호

    void Awake()
    {
        area = (RectTransform)transform;
        HideStick();
    }

    void OnDisable()
    {
        // 조작 방식을 바꾸거나 오브젝트가 꺼질 때 입력이 남아있지 않도록 정리
        ReleaseStick();
    }

    public Vector2 GetMoveDirection()
    {
        return direction;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (isHolding) return;

        isHolding = true;
        activePointerId = eventData.pointerId;

        // 누른 자리에 바탕을 옮겨서 보여줌
        background.anchoredPosition = ToLocalPoint(eventData);
        handle.anchoredPosition = Vector2.zero;
        direction = Vector2.zero;
        background.gameObject.SetActive(true);
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isHolding || eventData.pointerId != activePointerId) return;

        // 바탕 중심에서 손가락까지의 거리를 반지름 안으로 제한
        Vector2 offset = ToLocalPoint(eventData) - background.anchoredPosition;
        Vector2 clamped = Vector2.ClampMagnitude(offset, radius);
        handle.anchoredPosition = clamped;

        // 0 ~ 1 크기의 방향 벡터로 바꾸고 데드존 적용
        Vector2 normalized = clamped / radius;
        direction = normalized.magnitude < deadZone ? Vector2.zero : normalized;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (eventData.pointerId != activePointerId) return;

        ReleaseStick();
    }

    // 화면 좌표(픽셀)를 이 영역 기준의 UI 좌표로 변환
    private Vector2 ToLocalPoint(PointerEventData eventData)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            area, eventData.position, eventData.pressEventCamera, out Vector2 local);

        return local;
    }

    private void ReleaseStick()
    {
        isHolding = false;
        direction = Vector2.zero;
        HideStick();
    }

    private void HideStick()
    {
        if (background != null)
            background.gameObject.SetActive(false);
    }
}