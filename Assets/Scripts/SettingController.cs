using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingController : MonoBehaviour
{
    [Header("패널/버튼")]
    public GameManager gameManager;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject settingPanel;
    public GameObject recordButton;
    public GameObject settingButton;
    public TextMeshProUGUI scoreText;

    [Header("조작 설정")]
    public PlayerMovement playerMovement;
    public TiltInput tiltInput;
    public TMP_Dropdown controlModeDropdown;    // 항목 순서: 자동, 기울기, 조이스틱, 키보드 (ControlMode 순서와 같아야 함)
    public Slider sensitivitySlider;     // 권장 범위 1 ~ 5
    public Slider deadZoneSlider;        // 권장 범위 0 ~ 0.3

    void Start()
    {
        // 저장된 값을 UI에 보여준다.
        // SetValueWithoutNotify는 값만 바꾸고 OnValueChanged 이벤트는 일으키지 않는다 (불필요한 저장/적용 방지)
        if (controlModeDropdown != null)
            controlModeDropdown.SetValueWithoutNotify((int)InputSettings.Mode);

        if (sensitivitySlider != null)
            sensitivitySlider.SetValueWithoutNotify(InputSettings.Sensitivity);

        if (deadZoneSlider != null)
            deadZoneSlider.SetValueWithoutNotify(InputSettings.DeadZone);

    }

    public void ToggleCreditPanel()
    {
        settingPanel.SetActive(!settingPanel.activeSelf);

        // 창을 닫을 때 조작 설정을 디스크에 저장
        if (!settingPanel.activeSelf)
            InputSettings.Save();
    }

    public void SetSettingState()
    {
        if (!gameManager.isGameStarted)
        {
            startPanel.SetActive(!startPanel.activeSelf);
        }

        if (gameManager.isGameOver)
        {
            gameOverPanel.SetActive(!gameOverPanel.activeSelf);
            scoreText.gameObject.SetActive(!scoreText.gameObject.activeSelf);
        }

        recordButton.SetActive(!recordButton.activeSelf);
        settingButton.SetActive(!settingButton.activeSelf);
    }

    // ---- 아래는 설정 UI의 이벤트에 연결 (Dynamic 값 항목에서 선택) ----

    // Dropdown -> On Value Changed (float)
    public void OnControlModeChanged(int index)
    {
        InputSettings.Mode = (ControlMode)index;
        playerMovement.ApplyControlMode();
    }

    // Slider -> On Value Changed (float)
    public void OnSensitivityChanged(float value)
    {
        InputSettings.Sensitivity = value;
        tiltInput.ApplySettings();
    }

    // Slider -> On Value Changed (float)
    public void OnDeadZoneChanged(float value)
    {
        InputSettings.DeadZone = value;
        tiltInput.ApplySettings();
    }

    // Button -> On Click()
    public void OnCalibrateClicked()
    {
        tiltInput.Calibrate();
    }


    // 앱이 백그라운드로 가면 (전화가 오거나 홈 버튼) 모바일에서는 그대로 종료될 수 있어서 미리 저장
    private void OnApplicationPause(bool paused)
    {
        if (paused) InputSettings.Save();
    }
}
