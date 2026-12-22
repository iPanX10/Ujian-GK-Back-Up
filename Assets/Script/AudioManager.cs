using UnityEngine;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    public AudioClip backgroundMusic;
    public AudioClip buttonClickSfx;
    public AudioClip selectCharacterSfx;

    private const string BGM_VOLUME_KEY = "BGMVolume";
    private const string SFX_VOLUME_KEY = "SFXVolume";

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Load volume tersimpan (default 1f)
        if (bgmSource != null)
            bgmSource.volume = PlayerPrefs.GetFloat(BGM_VOLUME_KEY, 1f);

        if (sfxSource != null)
            sfxSource.volume = PlayerPrefs.GetFloat(SFX_VOLUME_KEY, 1f);
    }

    private void Start()
    {
        if (backgroundMusic != null)
        {
            PlayBGM(backgroundMusic);
        }
    }

    // Dipanggil otomatis oleh UIBantu.Tombol()
    public static void PasangKlik(Button tombol)
    {
        if (tombol == null) return;
        tombol.onClick.AddListener(() =>
        {
            if (Instance != null)
                Instance.PlayButtonClick();
        });
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (bgmSource == null || clip == null) return;
        if (bgmSource.clip == clip && bgmSource.isPlaying) return;

        bgmSource.clip = clip;
        bgmSource.loop = loop;
        bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource == null) return;
        bgmSource.Stop();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null) return;
        sfxSource.PlayOneShot(clip);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClickSfx);
    }

    public void PlaySelectCharacter()
    {
        PlaySFX(selectCharacterSfx);
    }

    public void SetBGMVolume(float volume)
    {
        float clamped = Mathf.Clamp01(volume);
        if (bgmSource != null)
            bgmSource.volume = clamped;

        PlayerPrefs.SetFloat(BGM_VOLUME_KEY, clamped);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        float clamped = Mathf.Clamp01(volume);
        if (sfxSource != null)
            sfxSource.volume = clamped;

        PlayerPrefs.SetFloat(SFX_VOLUME_KEY, clamped);
        PlayerPrefs.Save();
    }

    public void ToggleMuteBGM(bool isMuted)
    {
        if (bgmSource != null)
            bgmSource.mute = isMuted;
    }

    public void ToggleMuteSFX(bool isMuted)
    {
        if (sfxSource != null)
            sfxSource.mute = isMuted;
    }
}