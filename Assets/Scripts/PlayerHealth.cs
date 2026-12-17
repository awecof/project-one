using TMPro;
using UnityEngine;
using System.Collections;

/// <summary>
/// 플레이어의 체력과 피격 후 무적 시간을 관리한다
/// 최대 체력과 무적 시간은 GameModeConfig에서 가져온다
/// </summary>
public class PlayerHealth : MonoBehaviour
{
    public GameManager gameManager;
    public TextMeshProUGUI hpText;  // 비워두면 체력 표시를 하지 않음

    public int MaxHp { get; private set; } = 4;
    public int CurrentHp { get; private set; } = 4;
    public bool IsInvincible { get; private set; } = false;

    private SpriteRenderer spriteRenderer;
    private float invincibleTime = 1f;
    private Color originalColor;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;
    }

    void Start()
    {
        GameModeConfig config = gameManager.gameModeConfig;

        if (config != null)
        {
            MaxHp = Mathf.Max(1, config.maxHp);
            invincibleTime = config.invincibleTime;
        }

        CurrentHp = MaxHp;
        UpdateHpText();
    }

    /// <summary>
    /// 피해를 입힌다. 체력이 0이 되면 true를 반환한다
    /// 무적 중이면 아무 일도 하지 않고 false를 반환한다
    /// </summary>
    public bool TakeDamage(int amount = 1)
    {
        if (IsInvincible) return false;

        CurrentHp = Mathf.Max(0, CurrentHp - amount);
        UpdateHpText();

        if (CurrentHp <= 0) return true;

        StartCoroutine(InvincibleRoutine());

        return false;
    }

    public void Heal(int amount = 1)
    {
        CurrentHp = Mathf.Min(MaxHp, CurrentHp + amount);
        UpdateHpText();
    }

    private void UpdateHpText()
    {
        if (hpText == null) return;

        // 체력이 1뿐인 모드에서는 표시할 필요가 없음
        hpText.gameObject.SetActive(MaxHp > 1);
        hpText.text = $"HP : {CurrentHp}/{MaxHp}";
    }

    public IEnumerator InvincibleRoutine()
    {
        IsInvincible = true;
        float elapsed = 0f;

        while (elapsed < invincibleTime)
        {
            // 0.1초마다 반투명 <-> 불투명을 번갈아 보여줘서 무적 상태임을 알림
            bool faded = Mathf.FloorToInt(elapsed / 0.1f) % 2 == 0;
            spriteRenderer.color = new Color(originalColor.r, originalColor.g, originalColor.b, faded ? 0.3f : 1f);
            // 일시정지 중에는 무적 시간도 흐르지 않도록 scaled 시간 사용
            elapsed += Time.deltaTime;

            yield return null;
        }

        spriteRenderer.color = originalColor;
        IsInvincible = false;
    }
}
