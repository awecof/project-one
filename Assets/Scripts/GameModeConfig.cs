using UnityEngine;

/// <summary>
/// 게임 모드 하나의 규칙을 담는 설정 파일
/// </summary>

[CreateAssetMenu(fileName = "GameModeConfig", menuName = "Dodge/Game Mode Config")]
public class GameModeConfig : ScriptableObject
{
    [Header("식별")]
    public string modeId = "normal";        // 최고기록 저장 키에 쓰이므로 모드끼리 겹치면 안 됨
    public string displayName = "NORMAL";   // 모드 선택 화면에 표시할 이름

    [Header("총알 생성")]
    public float spawnInterval = 0.8f;      // 시작 생성 간격 (초)
    public float minInterval = 0.25f;       // 난이도가 올라도 이 값보다 짧아지지 않음
    public float difficultyRate = 0.005f;   // 초당 간격 감소량 (0이면 나이도 상승 없음)

    [Header("총알 모양/속도")]
    public Vector2 bulletScaleRange = Vector2.one;          // (최소, 최대) 크기 배율. 같으면 고정 크기
    public Vector2 maxDifficultySpeedRange = new(2f, 7f);   // 최대 난이도 이후 총알 속도 범위 (최소, 최대)

    [Header("규칙")]
    public bool allowPause = true;          // false면 일시정지와 콤보가 없는 모드
    public int maxHp = 1;                   // 1이면 기존처럼 한 대 맞으면 게임 오버
    public int invincibleTime = 1;        // 피격 후 무적 시간 (초)
    public float playerScale = 0.7f;
}
