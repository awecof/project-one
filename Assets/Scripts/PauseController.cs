using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    public GameManager gameManager;
    public ScoreManager scoreManager;
    public ComboManager comboManager;
    public GameObject pausePanel;
    public GameObject pauseButton;

    public bool allowPause = true;
    public bool isPaused = false;
    public int maxPauseCount = 3;
    private int pauseCount = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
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

        comboManager.OnPause();
        Bullet[] bullets = FindObjectsByType<Bullet>();
        foreach (Bullet bullet in bullets)
        {
            if (bullet != null)
            {
                bullet.SetRandomSpeed(bullet.minPauseSpeed, bullet.maxPauseSpeed);
            }
        }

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

        comboManager.OnResume();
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
