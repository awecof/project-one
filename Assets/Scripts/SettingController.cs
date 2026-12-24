using TMPro;
using Unity.VisualScripting;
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

    [Header("플레이어 크기")]
    public PlayerSizeController playerSizeController;
    public Slider playerSizeSlider;
    public TextMeshProUGUI playerSizeValueText;

    [Header("조작 설정")]
    public PlayerMovement playerMovement;
    public TiltInput tiltInput;
    public TMP_Dropdown inputModeDropdown;    // 항목 순서: 자동, 기울기, 조이스틱, 키보드 (ControlMode 순서와 같아야 함)
    public Slider sensitivitySlider;     // 권장 범위 1 ~ 5
    public Slider deadZoneSlider;        // 권장 범위 0 ~ 0.3
    public TextMeshProUGUI sensitivityValueText;
    public TextMeshProUGUI deadZoneValueText;

    void Start()
    {
        // 저장된 값을 UI에 보여준다.
        // SetValueWithoutNotify는 값만 바꾸고 OnValueChanged 이벤트는 일으키지 않는다 (불필요한 저장/적용 방지)
        if (inputModeDropdown != null)
            inputModeDropdown.SetValueWithoutNotify((int)InputSettings.InputMode);

        if (playerSizeSlider != null && playerSizeController != null)
        {
            playerSizeSlider.SetValueWithoutNotify(playerSizeController.CurrentScale);
            UpdatePlayerSizeText();
        }

        if (sensitivitySlider != null)
        {
            sensitivitySlider.SetValueWithoutNotify(InputSettings.Sensitivity);
            UpdateSensitivityText();
        }

        if (deadZoneSlider != null)
        {
            deadZoneSlider.SetValueWithoutNotify(InputSettings.DeadZone);
            UpdateDeadZoneText();
        }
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
        InputSettings.InputMode = (ControlMode)index;
        playerMovement.ApplyControlMode();
    }

    // Slider -> On Value Changed (float)
    public void OnPlayerSizeChanged(float value)
    {
        float rounded = Mathf.Round(value * 100f) / 100f;
        playerSizeSlider.SetValueWithoutNotify(rounded);
        playerSizeController.SetScale(rounded);
        UpdatePlayerSizeText();
    }

    // Slider -> On Value Changed (float)
    public void OnSensitivityChanged(float value)
    {
        float rounded = Mathf.Round(value * 100f) / 100f;
        sensitivitySlider.SetValueWithoutNotify(rounded); // 손잡이를 반올림한 값 위치로 이동
        InputSettings.Sensitivity = rounded;
        tiltInput.ApplySettings();
        UpdateSensitivityText();
    }

    // Slider -> On Value Changed (float)
    public void OnDeadZoneChanged(float value)
    {
        float rounded = Mathf.Round(value * 100f) / 100f;
        deadZoneSlider.SetValueWithoutNotify(rounded);
        InputSettings.DeadZone = rounded;
        tiltInput.ApplySettings();
        UpdateDeadZoneText();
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

    private void UpdatePlayerSizeText()
    {
        if (playerSizeValueText != null)
            playerSizeValueText.text = playerSizeController.CurrentScale.ToString("F2");

    }

    private void UpdateSensitivityText()
    {
        if (sensitivityValueText != null)
            sensitivityValueText.text = InputSettings.Sensitivity.ToString("F2");
    }

    private void UpdateDeadZoneText()
    {
        if (deadZoneValueText != null)
            deadZoneValueText.text = InputSettings.DeadZone.ToString("F2");
    }
}
