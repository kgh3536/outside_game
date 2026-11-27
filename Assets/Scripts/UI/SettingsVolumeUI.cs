using UnityEngine;
using UnityEngine.UI;

public class SettingsVolumeUI : MonoBehaviour
{
    [Header("Volume Sliders (0 - 1)")]
    public Slider bgmSlider;
    public Slider sfxSlider;

    private const string BgmKey = "BGMVolume";
    private const string SfxKey = "SFXVolume";
    private const float DefaultBgmVolume = 0.3f;
    private const float DefaultSfxVolume = 0.7f;

    private void Awake()
    {
        // Register once per instance. This works in both Title and Game scenes.
        if (bgmSlider != null)
            bgmSlider.onValueChanged.AddListener(OnBgmChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(OnSfxChanged);
    }

    private void OnEnable()
    {
        // Restore stored values without triggering callbacks or overwriting PlayerPrefs.
        if (bgmSlider != null)
            bgmSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(BgmKey, DefaultBgmVolume));

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SfxKey, DefaultSfxVolume));
    }

    private void OnDestroy()
    {
        if (bgmSlider != null)
            bgmSlider.onValueChanged.RemoveListener(OnBgmChanged);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(OnSfxChanged);
    }

    private void OnBgmChanged(float value)
    {
        value = Mathf.Clamp01(value);
        // The scene may not contain an AudioManager (e.g. setup in progress).
        // Still save the setting so a later scene can restore it in AudioManager.Awake().
        AudioManager manager = FindFirstObjectByType<AudioManager>();
        if (manager != null)
        {
            manager.SetBGMVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat(BgmKey, value);
            PlayerPrefs.Save();
            Debug.LogWarning("[Volume] AudioManager not found; BGM value saved for the next scene.");
        }
    }

    private void OnSfxChanged(float value)
    {
        value = Mathf.Clamp01(value);
        AudioManager manager = FindFirstObjectByType<AudioManager>();
        if (manager != null)
        {
            manager.SetSFXVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat(SfxKey, value);
            PlayerPrefs.Save();
            Debug.LogWarning("[Volume] AudioManager not found; SFX value saved for the next scene.");
        }
    }
}
