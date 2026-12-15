using UnityEngine;
using UnityEngine.UI;

public class PlayerSizeController : MonoBehaviour
{
    public GameManager gameManager;
    public Transform player;
    public GameObject PlayerSizeSlider;
    public float minScale = 0.5f;
    public float maxScale = 0.9f;
    public float defaultScale = 0.7f;

    private const string ScaleKey = "PlayerScale";

    public float CurrentScale { get; private set; }

    void Awake()
    {
        float scaleValue = PlayerPrefs.GetFloat(ScaleKey, defaultScale);
        ApplyScale(scaleValue);
        Slider playerSlider = PlayerSizeSlider.GetComponent<Slider>();

        if(playerSlider == null) return;

        playerSlider.value = scaleValue;
    }

    // 슬라이더의 OnValueChanged → Dynamic float 에서 이 메서드 선택
    public void SetScale(float scale)
    {
        if (gameManager.isGameStarted && !gameManager.isGameOver) return; // 게임 중 변경 금지 (꼼수 방지)

        ApplyScale(scale);
        PlayerPrefs.SetFloat(ScaleKey, CurrentScale);
    }

    private void ApplyScale(float scale)
    {
        CurrentScale = Mathf.Clamp(scale, minScale, maxScale);
        player.localScale = new Vector3(CurrentScale, CurrentScale, 1f);
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) PlayerPrefs.Save();
    }

    private void OnDestroy()
    {
        PlayerPrefs.Save();
    }
}
