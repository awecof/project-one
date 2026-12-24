using UnityEngine;

/// <summary>
/// 조작 방식. 순서(숫자)는 설정 화면 드롭다운의 항목 순서와 반드시 같아야 한다
/// </summary>
public enum ControlMode
{
    Auto = 0,       // 폰이면 기울기, PC면 키보드
    Tilt = 1,       // 폰 기울기
    Joystick = 2,   // 화면 터치 조이스틱
    Keyboard = 3    // PC 키보드
}

/// <summary>
/// 조작 관련 설정을 PlayerPrefs에 저장하고 읽는다
/// MonoBehaviour가 아닌 static 클래스라서 어느 스크립트에서든 InputSettings.Mode처럼 바로 쓸 수 있다
/// </summary>
public static class InputSettings
{
    private const string InputModeKey = "Input_Mode";
    private const string SensitivityKey = "Input_Sensitivity";
    private const string DeadZoneKey = "Input_DeadZone";

    public const float DefaultSensitivity = 3f;
    public const float DefaultDeadZone = 0.06f;

    public static ControlMode InputMode
    {
        get => (ControlMode)PlayerPrefs.GetInt(InputModeKey, (int)ControlMode.Auto);
        set => PlayerPrefs.SetInt(InputModeKey, (int)value);
    }

    public static float Sensitivity
    {
        get => PlayerPrefs.GetFloat(SensitivityKey, DefaultSensitivity);
        set => PlayerPrefs.SetFloat(SensitivityKey, value);
    }

    public static float DeadZone
    {
        get => PlayerPrefs.GetFloat(DeadZoneKey, DefaultDeadZone);
        set => PlayerPrefs.SetFloat(DeadZoneKey, value);
    }

    /// <summary>
    /// 슬라이더를 끄는 동안에는 값이 수십 번 바뀌므로 매번 저장하지 않고
    /// 설정 창을 닫을 때나 앱이 백그라운드로 갈 때 한 번만 호출한다
    /// </summary>
    public static void Save()
    {
        PlayerPrefs.Save();
    }
}
