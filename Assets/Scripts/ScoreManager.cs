using TMPro;
using UnityEngine;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    [Header("참조")]
    public GameManager gameManager;
    public PauseController pauseController;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;

    [Header("보너스 팝업")]
    [SerializeField] private TMP_Text bonusPopupText;
    [SerializeField] private float popupDuration = 0.7f;
    [SerializeField] private float floatUpDistance = 40f;
    private Coroutine popupCoroutine;
    private Vector2 popupDefaultPos;

    private float currentScore = 0f;
    private float surviveTime = 0f;

    // 도전 과제, 기록 화면 등 다른 스크립트가 읽을 수 있게 공개 (수정은 불가)
    public float CurrentScore => currentScore;
    public float SurviveTime => surviveTime;

    void Awake()
    {
        if (bonusPopupText != null)
            popupDefaultPos = bonusPopupText.rectTransform.anchoredPosition;
    }

    void Update()
    {
        // 플레이 중에만 점수가 오른다 (일시정지, 게임 오버 제외)
        if (gameManager.isGameStarted && !pauseController.isPaused && !gameManager.isGameOver)
        {
            float deltaTime = Time.deltaTime;
            currentScore += deltaTime;
            surviveTime += deltaTime;
            scoreText.text = "SCORE : " + currentScore.ToString("F2");
        }
    }

    /// <summary>
    /// 지금 화면 안에 있고 아직 보너스로 세지 않은 총알의 수를 반환하고, 센 총알에 표시를 남긴다
    /// 화면 밖 총알은 표시하지 않으므로 나중에 화면에 들어오면 다시 셀수 있다
    /// 한 번 센 총알은 다시 세지 않는다 (같은 총알로 점수를 반복해서 얻는 것을 방지)
    /// </summary>
    public int CountNewVisibleBullets()
    {
        int count = 0;
        Bullet[] bullets = FindObjectsByType<Bullet>();

        foreach (Bullet bullet in bullets)
        {
            if (bullet.hasCountedBonus || !bullet.IsVisible) continue;

            bullet.hasCountedBonus = true;
            count++;
        }

        return count;
    }

    public void AddResumeBonus(int bonus)
    {
        if (bonus <= 0) return;

        currentScore += bonus;
        ShowBonusPopup(bonus);
    }

    private void ShowBonusPopup(int bonus)
    {
        // 팝업이 겹치지 않도록 진행 중인 것은 끊고 새로 시작
        if (popupCoroutine != null)
            StopCoroutine(popupCoroutine);

        popupCoroutine = StartCoroutine(BonusPopupRoutine(bonus));
    }

    private IEnumerator BonusPopupRoutine(int bonus)
    {
        RectTransform rect = bonusPopupText.rectTransform;
        Color baseColor = bonusPopupText.color;

        bonusPopupText.text = $"+{bonus}";
        rect.anchoredPosition = popupDefaultPos;
        bonusPopupText.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f);
        bonusPopupText.gameObject.SetActive(true);

        float elapsed = 0f;
        Vector2 targetPos = popupDefaultPos + Vector2.up * floatUpDistance;

        while (elapsed < popupDuration)
        {
            // 팝업은 timeScale이 0이어도 (정지 직후) 움직여야 하므로 unscaled 시간을 사용
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popupDuration);

            // 처음엔 빠르게, 끝에서 느리게 올라가는 easeOut
            float easeOut = 1f - Mathf.Pow(1f - t, 2f);
            rect.anchoredPosition = Vector2.Lerp(popupDefaultPos, targetPos, easeOut);

            // 앞 40%는 선명하게 유지하고 나머지 60% 동안 투명해짐
            float alpha = t < 0.4f ? 1f : 1f - ((t - 0.4f) / 0.6f);
            bonusPopupText.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }

        bonusPopupText.gameObject.SetActive(false);
        popupCoroutine = null;
    }

    /// <summary>
    /// 게임 오버 시 호출. 모드별로 따로 최고 기록을 저장한다
    /// </summary>
    public void CompareBestScore()
    {
        string modeId = gameManager.gameModeConfig != null ? gameManager.gameModeConfig.modeId : "normal";
        string scoreKey = "BestScore_" + modeId;
        string timeKey = "BestTime_" + modeId;

        float bestScore = PlayerPrefs.GetFloat(scoreKey, 0f);
        float bestTime = PlayerPrefs.GetFloat(timeKey, 0f);
        bool changed = false;   // 기록이 바뀌었을 때만 저장

        if (currentScore > bestScore)
        {
            bestScore = currentScore;
            PlayerPrefs.SetFloat(scoreKey, bestScore);
            changed = true;
        }

        if (surviveTime > bestTime)
        {
            bestTime = surviveTime;
            PlayerPrefs.SetFloat(timeKey, bestTime);
            changed = true;
        }

        // 모바일은 앱이 강제 종료되면 저장되지 않은 값이 사라지므로 즉시 저장
        if (changed)
            PlayerPrefs.Save();

        bestScoreText.text = "BEST : " + bestScore.ToString("F2");
    }
}
