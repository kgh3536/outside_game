using UnityEngine;
using UnityEngine.UI;

public class SettingsVolumeUI : MonoBehaviour
{
    public Slider bgmSlider;
    public Slider sfxSlider;

    private void OnEnable()
    {
        float bgmVolume =
            PlayerPrefs.GetFloat("BGMVolume", 0.3f);

        float sfxVolume =
            PlayerPrefs.GetFloat("SFXVolume", 0.7f);

        if (bgmSlider != null)
            bgmSlider.SetValueWithoutNotify(bgmVolume);

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(sfxVolume);
    }
}
