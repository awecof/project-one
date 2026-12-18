using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public GameManager gameManager;
    public AudioClip startBgmClip;
    public AudioClip mainBgmClip;
    public AudioClip gameOverBgmClip;
    public AudioClip invincibleSfxClip;
    public AudioClip healSfxClip;
    public AudioClip overSfxClip;
    public AudioClip[] hitSfxClips;
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    public static int lastHitIndex = -1;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlayBgm(startBgmClip);
    }

    public void PlayBgm(AudioClip clip, float volume = 1f, bool loop = true)
    {
        if (bgmSource == null || clip == null) return;

        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.volume = volume;
        bgmSource.loop = loop;
        bgmSource.Play();
    }
    public void PlaySfx(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayRandomSound(AudioClip[] clips, ref int lastIndex)
    {
        if (clips == null ||
            clips.Length == 0 ||
            sfxSource == null)
        {
            return;
        }

        if (clips.Length == 1)
        {
            lastIndex = 0;
            PlaySfx(clips[0]);
            return;
        }

        int index = Random.Range(0, clips.Length);

        CompareSoundWithLast(ref index, lastIndex, clips);
        sfxSource.PlayOneShot(clips[index]);
        lastIndex = index;
    }

    private void CompareSoundWithLast(ref int index, int lastIndex, AudioClip[] clips)
    {
        if (index == lastIndex)
        {
            index = (index + 1) % clips.Length;
        }
    }
}
