using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PauseController : MonoBehaviour
{
    public GameManager gameManager;
    public ScoreManager scoreManager;
    public GameObject pausePanel;
    public GameObject pauseButton;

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
        if (!gameManager.isGameStarted || gameManager.isGameOver || isPaused) return;

        isPaused = true;
        Time.timeScale = 0f;
        float targetAlpha = Mathf.Clamp01((float)pauseCount / maxPauseCount);
        SetPauseOverlayAlpha(targetAlpha);

        Bullet[] bullets = FindObjectsByType<Bullet>();
        foreach (Bullet bullet in bullets)
        {
            if (bullet != null)
            {
                bullet.SetRandomSpeed(bullet.minPauseSpeed, bullet.maxPauseSpeed);
            }
        }

        if (pauseCount < maxPauseCount)
            pauseCount++;

        if (pausePanel != null) pausePanel.SetActive(true);
    }

    public void ResumeGame()
    {
        if (!isPaused) return;

        scoreManager.AddResumeBonus(scoreManager.CountBulletsBeing());
        isPaused = false;
        Time.timeScale = 1f;

        if (pausePanel != null) pausePanel.SetActive(false);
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
