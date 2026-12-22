using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [Header("참조")]
    public SoundManager soundManager;
    public ScoreManager scoreManager;
    public PauseController pauseController;
    public BulletSpawner bulletSpawner;
    public TiltInput tiltInput;             // 폰 기울기 보정용 (PC에서는 비워둬도 됨)
    public PlayerHealth playerHealth;
    public GameObject startPanel;
    public GameObject gameOverPanel;
    public GameObject recordButton;
    public GameObject settingButton;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI hpText;

    [Header("모드")]
    public GameModeConfig gameModeConfig;   // 이번 판의 규칙. 비어 있으면 각 컴포넌트의 인스펙터 값을 사용

    public bool isGameStarted = false;
    public bool isGameOver = false;

    // 씬을 다시 불러와도 유지되는 static: "재시작이면 시작 화면을 건너 뛴다"는 표시
    private static bool isRestarting = false;

    void Awake()
    {
        // 일시정지 허용 여부를 모드 설정에서 가져옴
        // BulletSpawner 등 다른 스크립트도 Awake에서 gameModeConfig를 읽는데,
        // gameModeConfig는 인스펙터에 저장된 값이라 Awake 실행 순서와 상관없이 안전하다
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
        recordButton.SetActive(false);
        settingButton.SetActive(false);
        startPanel.SetActive(false);
        scoreText.gameObject.SetActive(true);
        hpText.gameObject.SetActive(playerHealth.MaxHp > 1);
        pauseController.pauseButton.SetActive(pauseController.allowPause);
        soundManager.PlayBgm(soundManager.mainBgmClip);

        // 시작 순간의 폰 자세를 기울기 0으로 삼는다
        if (tiltInput != null) tiltInput.Calibrate();
    }

    public void EndGame()
    {
        pauseController.ResumeGame();   // 일시정지 중 죽는 경우를 대비해 먼저 해제

        isGameOver = true;
        recordButton.SetActive(true);
        settingButton.SetActive(true);
        gameOverPanel.SetActive(true);
        pauseController.pauseButton.SetActive(false);
        hpText.gameObject.SetActive(false);
        soundManager.PlayBgm(soundManager.gameOverBgmClip);
        bulletSpawner.maxDifficultyTimer = 20f; // 게임 오버 연출용 총알이 랜담 속도로 나오게 함

        scoreManager.CompareBestScore();
    }

    public void RestartGame()
    {
        isRestarting = true;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
