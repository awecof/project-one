using UnityEngine;

public class ComboManager : MonoBehaviour
{
    public GameManager gameManager;
    public ScoreManager scoreManager;
    public PauseController pauseController;
    public BulletSpawner bulletSpawner;

    [Header("콤보 규칙")]
    public float comboWindow = 3f;
    public float minPauseGap = 0.5f;
    public int maxCombo = 5;

    [Header("콤보별 값 (0번 째 = 1콤보)")]
    public float[] speedMultipliers = { 1f, 2f, 3f };
    public int[] extraBullets = { 1, 2, 3 };

    private float lastPauseTime = float.NegativeInfinity;
    private bool pauseCounted = false;

    public int Combo { get; private set; }
    public float TimeLeft => Combo > 0
        ? Mathf.Max(0f, comboWindow - (Time.time - lastPauseTime))
        : 0f;

    void Awake()
    {
        Bullet.globalSpeedMultiplier = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Combo == 0) return;

        bool expired = !pauseController.isPaused && Time.time - lastPauseTime > comboWindow;

        if (expired || gameManager.isGameOver)
            ResetCombo();
    }

    public void OnPause()
    {
        pauseCounted = false;

        float gap = Time.time - lastPauseTime;

        if (Combo > 0 && gap < minPauseGap) return;

        Combo = (Combo > 0 && gap <= comboWindow)
            ? Mathf.Min(Combo + 1, maxCombo)
            : 1;
        lastPauseTime = Time.time;
        pauseCounted = true;
    }

    public void OnResume()
    {
        if (!pauseCounted) return;

        pauseCounted = false;
        int index = Mathf.Clamp(Combo - 1, 0, speedMultipliers.Length - 1);
        int newBullets = scoreManager.CountNewVisibleBullets();
        int extraIndex = Mathf.Clamp(Combo - 1, 0, extraBullets.Length - 1);
        Bullet.globalSpeedMultiplier = speedMultipliers[index];
        scoreManager.AddResumeBonus(newBullets * Combo);
        bulletSpawner.SpawnExtraBullets(extraBullets[extraIndex]);
    }

    public void ResetCombo()
    {
        Combo = 0;
        Bullet.globalSpeedMultiplier = 1f;
    }
}
