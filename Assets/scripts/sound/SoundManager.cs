using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    [Header("Sources")]
    public AudioSource sfxSource;
    public AudioSource bgmSource;

    [Header("SFX")]
    public AudioClip click;
    public AudioClip pass;
    public AudioClip fail;
    public AudioClip damage;
    public AudioClip gameOver;

    [Header("BGM")]
    public AudioClip menuBgm;
    public AudioClip playBgm;

    [Header("Volumn")]
    public float SFXVol;
    public float BMGVol;

    void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (clip == null) return;
        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void SetSFXVolume(float v)
    {
        v = SFXVol;
        sfxSource.volume = v;
    }

    public void SetBGMVolume(float v)
    {
        v = BMGVol;
        bgmSource.volume = v;
    }
}
