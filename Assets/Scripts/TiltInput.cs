using UnityEngine;
using UnityEngine.InputSystem;

public class TiltInput : MonoBehaviour, IPlayerInput
{
    public float deadZone = InputSettings.DefaultDeadZone;  // 기울기가 이 값보다 작으면 무시 (손 떨림 방지)
    public float sensitivity = InputSettings.DefaultSensitivity;    // 기울기에 곱하는 배율
    Vector3 neutral;    // 기준 자세 (이 자세를 기울기 0으로 취급)

    void Awake()
    {
        ApplySettings();
    }

    void OnEnable()
    {
        // 가속도 센서는 켜줘야 값이 들어옴 (PC에는 센서가 없어서 null)
        if (Accelerometer.current != null)
            InputSystem.EnableDevice(Accelerometer.current);
    }

    /// <summary>
    /// 설정 화면에서 저장한 감도, 데드존을 불러온다. 슬라이더가 바뀔 때마다 호출된다
    /// </summary>
    public void ApplySettings()
    {
        deadZone = InputSettings.DeadZone;
        sensitivity = InputSettings.Sensitivity;
    }

    /// <summary>
    /// 지금 폰 자세를 기준(0)으로 삼는다
    /// </summary>
    public void Calibrate()
    {
        if (Accelerometer.current == null) return;

        neutral = Accelerometer.current.acceleration.ReadValue();
    }

    public Vector2 GetMoveDirection()
    {
        if (Accelerometer.current == null) return Vector2.zero;

        Vector3 d = Accelerometer.current.acceleration.ReadValue() - neutral;
        Vector2 raw = new Vector2(d.x, d.y);

        if (raw.magnitude < deadZone) return Vector2.zero;

        return Vector2.ClampMagnitude(raw * sensitivity, 1f);
    }
}
