using TMPro;
using UnityEngine;
using System.Collections;

public class ScoreManager : MonoBehaviour
{
    public GameManager gameManager;
    public PauseController pauseController;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bestScoreText;
    [SerializeField] private TMP_Text bonusPopupText;
    [SerializeField] private float popupDuration = 0.7f;
    [SerializeField] private float floatUpDistance = 40f;
    private Coroutine popupCoroutine;

    private Vector2 popupDefaultPos;
    private float currentScore = 0f;
    private float surviveTime = 0f;

    void Awake()
    {
        if (bonusPopupText != null)
            popupDefaultPos = bonusPopupText.rectTransform.anchoredPosition;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.isGameStarted && !pauseController.isPaused && !gameManager.isGameOver)
        {
            float deltaTime = Time.deltaTime;
            currentScore += deltaTime;
            surviveTime += deltaTime;
            scoreText.text = "SCORE : " + currentScore.ToString("F2");
        }
    }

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
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / popupDuration);

            float easeOut = 1f - Mathf.Pow(1f - t, 2f);
            rect.anchoredPosition = Vector2.Lerp(popupDefaultPos, targetPos, easeOut);

            float alpha = t < 0.4f ? 1f : 1f - ((t - 0.4f) / 0.6f);
            bonusPopupText.color = new Color(baseColor.r, baseColor.g, baseColor.b, alpha);

            yield return null;
        }

        bonusPopupText.gameObject.SetActive(false);
        popupCoroutine = null;
    }

    public void CompareBestScore()
    {
        bool changed = false;
        float bestScore = PlayerPrefs.GetFloat("BestScore", 0f);
        float bestTime = PlayerPrefs.GetFloat("BestTime", 0f);

        if (currentScore > bestScore)
        {
            changed = true;
            bestScore = currentScore;
            PlayerPrefs.SetFloat("BestScore", bestScore);
        }

        if (surviveTime > bestTime)
        {
            changed = true;
            bestTime = surviveTime;
            PlayerPrefs.SetFloat("BestTime", bestTime);
        }

        if (changed)
            PlayerPrefs.Save();

        bestScoreText.text = "BEST : " + bestScore.ToString("F2");
    }
}
