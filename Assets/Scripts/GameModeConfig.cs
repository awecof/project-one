using UnityEngine;

public class GameModeConfig : MonoBehaviour
{
    public string modeId;
    public float spawnInterval = 0.8f;
    public float minInterval = 0.25f;
    public float difficultyRate = 0.005f;
    public Vector2 bulletScaleRange = Vector2.one;
    public Vector2 speedRange = new(2f, 7f);
    public bool allowPause = true;
    public float playerScale = 0.7f;
}
