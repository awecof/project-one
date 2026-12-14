using UnityEngine;
using UnityEngine.InputSystem;

public class TiltInput : MonoBehaviour, IPlayerInput
{
    public float deadZone = 0.05f;
    public float sensitivity = 2f;
    Vector3 neutral;

    void OnEnable()
    {
        if (Accelerometer.current != null)
            InputSystem.EnableDevice(Accelerometer.current);
    }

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
