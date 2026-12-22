using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    public GameManager gameManager;
    public SoundManager soundManager;
    public PlayerHealth playerHealth;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // 하트: 체력 회복 후 사라짐
        if (other.CompareTag("Heart"))
        {
            soundManager.PlaySfx(soundManager.healSfxClip);
            playerHealth.Heal();
            Destroy(other.gameObject);
            return;
        }

        if (!other.CompareTag("Bullet")) return;

        // 무적 중에는 총알이 사라진다
        if (playerHealth.IsInvincible)
        {
            soundManager.PlaySfx(soundManager.invincibleSfxClip);
            other.GetComponent<Bullet>().Release();
            return;
        }

        if (playerHealth.CurrentHp > 1)
            soundManager.PlayRandomSound(soundManager.hitSfxClips, ref SoundManager.lastHitIndex);
        else
            soundManager.PlaySfx(soundManager.overSfxClip);

        bool dead = playerHealth.TakeDamage();

        if (dead)
        {
            // 마지막 총알은 게임 오버 화면에 그대로 남겨둠
            gameObject.SetActive(false);
            gameManager.EndGame();
        }
        else
        {
            // 살아남은 경우: 맞은 총알은 사라지게 해서 같은 총알에 연속으로 맞는 것을 방지
            Bullet bullet = other.GetComponent<Bullet>();

            if (bullet != null) bullet.Release();
        }
    }
}
