
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanelUI : MonoBehaviour
{
    [Header("Volume Sliders")]
    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider soundSlider;

    [Header("Vibration Toggle")]
    [SerializeField] private Toggle vibrationToggle;

    private SoundManager soundManager;

    private void Start()
    {
        soundManager = SoundManager.Instance;

        if (soundManager == null)
        {
            Debug.LogError(
                "SettingsPanelUI: SoundManager not found!",
                this
            );

            enabled = false;
            return;
        }

        // Set slider ranges.
        if (musicSlider != null)
        {
            musicSlider.minValue = 0f;
            musicSlider.maxValue = 1f;

            musicSlider.SetValueWithoutNotify(
                soundManager.MusicVolume
            );

            musicSlider.onValueChanged.AddListener(
                ChangeMusicVolume
            );
        }

        if (soundSlider != null)
        {
            soundSlider.minValue = 0f;
            soundSlider.maxValue = 1f;

            soundSlider.SetValueWithoutNotify(
                soundManager.SFXVolume
            );

            soundSlider.onValueChanged.AddListener(
                ChangeSoundVolume
            );
        }

        if (vibrationToggle != null)
        {
            vibrationToggle.SetIsOnWithoutNotify(
                soundManager.VibrationEnabled
            );

            vibrationToggle.onValueChanged.AddListener(
                ChangeVibration
            );
        }
    }

    public void ChangeMusicVolume(float volume)
    {
        if (soundManager != null)
            soundManager.SetMusicVolume(volume);
    }

    public void ChangeSoundVolume(float volume)
    {
        if (soundManager != null)
            soundManager.SetSFXVolume(volume);
    }

    public void ChangeVibration(bool isEnabled)
    {
        if (soundManager != null)
            soundManager.SetVibration(isEnabled);
    }

    public void PlayButtonClick()
    {
        if (soundManager != null)
            soundManager.PlayClick();
    }

    private void OnDestroy()
    {
        if (musicSlider != null)
        {
            musicSlider.onValueChanged.RemoveListener(
                ChangeMusicVolume
            );
        }

        if (soundSlider != null)
        {
            soundSlider.onValueChanged.RemoveListener(
                ChangeSoundVolume
            );
        }

        if (vibrationToggle != null)
        {
            vibrationToggle.onValueChanged.RemoveListener(
                ChangeVibration
            );
        }
    }
}
