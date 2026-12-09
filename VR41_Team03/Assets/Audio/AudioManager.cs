using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Audio Sources")]
    public AudioSource bgmSource;
    public AudioSource seSource;

    [Header("BGM")]
    public AudioClip bgmClip;

    [Header("SE")]
    public AudioClip attackSE;
    public AudioClip damageSE;
    public AudioClip itemSE;
    public AudioClip buttonSE;

    [Header("Volume")]
    [Range(0f, 1f)]
    public float bgmVolume = 0.5f;

    [Range(0f, 1f)]
    public float seVolume = 1.0f;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        bgmSource.volume = bgmVolume;
        seSource.volume = seVolume;
    }

    void Start()
    {
        PlayBGM();
    }

    // BGM再生
    public void PlayBGM()
    {
        if (bgmClip == null) return;

        bgmSource.clip = bgmClip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    // BGM停止
    public void StopBGM()
    {
        bgmSource.Stop();
    }

    // BGM音量変更
    public void SetBGMVolume(float volume)
    {
        bgmVolume = Mathf.Clamp01(volume);
        bgmSource.volume = bgmVolume;
    }

    // SE再生
    public void PlaySE(AudioClip clip)
    {
        if (clip == null) return;

        seSource.PlayOneShot(clip, seVolume);
    }

    // 攻撃音
    public void PlayAttackSE()
    {
        PlaySE(attackSE);
    }

    // ダメージ音
    public void PlayDamageSE()
    {
        PlaySE(damageSE);
    }

    // アイテム取得音
    public void PlayItemSE()
    {
        PlaySE(itemSE);
    }

    // ボタン音
    public void PlayButtonSE()
    {
        PlaySE(buttonSE);
    }

    // SE音量変更
    public void SetSEVolume(float volume)
    {
        seVolume = Mathf.Clamp01(volume);
        seSource.volume = seVolume;
    }
}