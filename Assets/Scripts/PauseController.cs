using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    [Header("참조")]
    public GameManager gameManager;
    public ComboManager comboManager;
    public GameObject pausePanel;
    public GameObject pauseButton;

    [Header("규칙")]
    public bool allowPause = true;  // GameManager가 모드 설정에 맞춰 덮어씀
    public int maxPauseCount = 3;   // 이 횟수까지 일시정지 화면이 점점 어두워짐

    public bool isPaused = false;
    private int pauseCount = 0;

    void Update()
    {
        if (!allowPause) return;

        if (gameManager.isGameStarted &&
            !gameManager.isGameOver &&
            Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            TogglePause();
        }
    }

    public void TogglePause()
    {
        if (!isPaused)
            PauseGame();
        else
            ResumeGame();
    }

    public void PauseGame()
    {
        if (!allowPause ||
            !gameManager.isGameStarted ||
            gameManager.isGameOver ||
            isPaused)
        {
            return;
        }

        isPaused = true;
        Time.timeScale = 0f;

        if (pausePanel != null) pausePanel.SetActive(true);

        if (comboManager != null) comboManager.OnPause();   // 콤보 판정 (보상은 재개할 때 지급)

        // 정지할 때마다 화면 안 총알 속도를 랜덤으로 다시 뽑음
        Bullet[] bullets = FindObjectsByType<Bullet>();
        foreach (Bullet bullet in bullets)
        {
            bullet.SetRandomSpeed(bullet.minPauseSpeed, bullet.maxPauseSpeed);

        }

        // 정지 횟수가 늘수록 배경이 어두워짐 (0 -> 1)
        float targetAlpha = Mathf.Clamp01((float)pauseCount / maxPauseCount);
        SetPauseOverlayAlpha(targetAlpha);

        if (pauseCount < maxPauseCount)
            pauseCount++;
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);

        // 재개 시점에 점수 보너스, 배속, 추가 총알을 한꺼번에 처리
        if (comboManager != null) comboManager.OnResume();
    }

    private void SetPauseOverlayAlpha(float alpha)
    {
        if (pausePanel == null) return;

        Image panelImage = pausePanel.GetComponent<Image>();

        if (panelImage == null) return;

        Color c = panelImage.color;
        c.a = alpha;
        panelImage.color = c;
    }
}
