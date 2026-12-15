using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public SoundManager soundManager;
    public ScoreManager scoreManager;
    public PauseController pauseController;
    public BulletSpawner bulletSpawner;
    public TiltInput tiltInput;
    public GameModeConfig gameModeConfig;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject settingButton;

    public bool isGameStarted = false;
    public bool isGameOver = false;
    private static bool isRestarting = false;

    void Awake()
    {
        if (gameModeConfig != null)
            pauseController.allowPause = gameModeConfig.allowPause;
    }

    void Start()
    {
        if (isRestarting)
        {
            isRestarting = false;
            StartGame();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isGameOver &&
            Keyboard.current != null &&
            Keyboard.current.rKey.wasPressedThisFrame)
        {
            RestartGame();
        }
    }

    public void StartGame()
    {
        isGameStarted = true;
        settingButton.SetActive(false);
        startPanel.SetActive(false);
        pauseController.pauseButton.SetActive(pauseController.allowPause);
        soundManager.PlayBgm(soundManager.mainBgmClip);

        if (tiltInput != null) tiltInput.Calibrate();
    }

    public void EndGame()
    {
        pauseController.ResumeGame();

        isGameOver = true;
        settingButton.SetActive(true);
        gameOverPanel.SetActive(true);
        pauseController.pauseButton.SetActive(false);
        soundManager.PlayBgm(soundManager.gameOverBgmClip);
        bulletSpawner.maxDifficultyTimer = 20f;

        scoreManager.CompareBestScore();
    }

    public void RestartGame()
    {
        isRestarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
