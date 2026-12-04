
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip bgMusic;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip clickSound;
    [SerializeField] private AudioClip coinsCollect;
    [SerializeField] private AudioClip coinsReward;
    [SerializeField] private AudioClip enemyHit;
    [SerializeField] private AudioClip skillFire;
    [SerializeField] private AudioClip skillsCollect;

    private const string MusicVolumeKey = "MusicVolume";
    private const string SFXVolumeKey = "SFXVolume";
    private const string VibrationKey = "VibrationEnabled";

    public float MusicVolume { get; private set; }
    public float SFXVolume { get; private set; }
    public bool VibrationEnabled { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadSettings();
        SetupAudioSources();
        PlayBackgroundMusic();
    }

    private void OnEnable()
    {
        if (Instance == this)
        {
            RewardPickup.OnRewardCollected += HandleRewardCollected;
        }
    }

    private void OnDisable()
    {
        RewardPickup.OnRewardCollected -= HandleRewardCollected;
    }

    private void SetupAudioSources()
    {
        if (musicSource != null)
        {
            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.volume = MusicVolume;
            musicSource.clip = bgMusic;
        }

        if (sfxSource != null)
        {
            sfxSource.playOnAwake = false;
            sfxSource.volume = SFXVolume;
        }
    }

    private void LoadSettings()
    {
        MusicVolume = PlayerPrefs.GetFloat(
            MusicVolumeKey,
            0.5f
        );

        SFXVolume = PlayerPrefs.GetFloat(
            SFXVolumeKey,
            0.5f
        );

        VibrationEnabled = PlayerPrefs.GetInt(
            VibrationKey,
            1
        ) == 1;
    }

    public void PlayBackgroundMusic()
    {
        if (musicSource == null || bgMusic == null)
            return;

        musicSource.clip = bgMusic;
        musicSource.volume = MusicVolume;

        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    public void SetMusicVolume(float volume)
    {
        MusicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
            musicSource.volume = MusicVolume;

        PlayerPrefs.SetFloat(MusicVolumeKey, MusicVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        SFXVolume = Mathf.Clamp01(volume);

        if (sfxSource != null)
            sfxSource.volume = SFXVolume;

        PlayerPrefs.SetFloat(SFXVolumeKey, SFXVolume);
        PlayerPrefs.Save();
    }

    public void SetVibration(bool enabled)
    {
        VibrationEnabled = enabled;

        PlayerPrefs.SetInt(
            VibrationKey,
            VibrationEnabled ? 1 : 0
        );

        PlayerPrefs.Save();
    }

    private void PlaySound(AudioClip clip)
    {
        if (clip == null)
        {
            Debug.LogWarning("SoundManager: AudioClip is not assigned!");
            return;
        }

        if (sfxSource == null)
        {
            Debug.LogError("SoundManager: SFX AudioSource is missing!");
            return;
        }

        if (SFXVolume <= 0f)
            return;

        sfxSource.PlayOneShot(clip);
    }

    private void HandleRewardCollected(
        RewardPickup.RewardType type,
        int amount)
    {
        switch (type)
        {
            case RewardPickup.RewardType.Gold:
                PlayCoinsCollect();
                break;

            case RewardPickup.RewardType.Experience:
                PlaySkillsCollect();
                break;

            case RewardPickup.RewardType.Health:
                break;

            case RewardPickup.RewardType.Shield:
                break;
        }
    }

    public void PlayClick()
    {
        PlaySound(clickSound);
    }

    public void PlayCoinsCollect()
    {
        PlaySound(coinsCollect);
    }

    public void PlayCoinsReward()
    {
        PlaySound(coinsReward);
    }

    public void PlayEnemyHit()
    {
        PlaySound(enemyHit);
    }

    public void PlaySkillFire()
    {
        PlaySound(skillFire);
    }

    public void PlaySkillsCollect()
    {
        PlaySound(skillsCollect);
    }

    public void Vibrate()
    {
        if (!VibrationEnabled)
            return;

#if UNITY_ANDROID || UNITY_IOS
        Handheld.Vibrate();
#endif
    }

    private void OnDestroy()
    {
        RewardPickup.OnRewardCollected -= HandleRewardCollected;

        if (Instance == this)
            Instance = null;
    }
}
