using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public GameManager gameManager;
    public SoundManager soundManager;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Bullet"))
        {
            gameManager.EndGame();
            gameObject.SetActive(false);
            soundManager.PlayRandomSound(soundManager.hitSfxClips, ref SoundManager.lastHitIndex);
        }   
    }
}
