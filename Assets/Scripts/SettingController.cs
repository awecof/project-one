using TMPro;
using UnityEngine;

public class SettingController : MonoBehaviour
{
    public GameManager gameManager;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject settingPanel;
    public GameObject recordButton;
    public GameObject settingButton;
    public TextMeshProUGUI scoreText;

    public void ToggleCreditPanel()
    {
        settingPanel.SetActive(!settingPanel.activeSelf);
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
}
