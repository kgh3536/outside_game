using UnityEngine;

public class AudioManager : MonoBehaviour
{
    [Header("Audio 설정")]
    public AudioSource sfxSource;

    [Header("전투 효과음")]
    public AudioClip swordSwing;
    public AudioClip enemyHit;
    public AudioClip playerHit;
    public AudioClip enemyDeath;

    [Header("BGM 설정")]
    public AudioSource bgmSource;

    public AudioClip forestBGM;
    public AudioClip mansionBGM;
    public AudioClip mazeBGM;
    public AudioClip battleBGM;
    public AudioClip bossBGM;

    [Header("게임오버 BGM")]
    public AudioClip gameOverBGM;

    public void PlaySFX(AudioClip clip)
    {
        if (sfxSource == null || clip == null)
            return;

        sfxSource.PlayOneShot(clip);
    }

    public void PlaySwordSwing()
    {
        PlaySFX(swordSwing);
    }

    public void PlayEnemyHit()
    {
        PlaySFX(enemyHit);
    }

    public void PlayPlayerHit()
    {
        Debug.Log(
            "[SFX] 플레이어 피격 효과음 호출",
            this
        );

        PlaySFX(playerHit);
    }

    public void PlayEnemyDeath()
    {
        PlaySFX(enemyDeath);
    }

    public void PlayBGM(AudioClip clip)
    {
        if (bgmSource == null || clip == null)
            return;

        // 같은 음악이 이미 재생 중이라면 다시 시작하지 않음
        if (bgmSource.clip == clip && bgmSource.isPlaying)
            return;

        bgmSource.Stop();

        bgmSource.volume = PlayerPrefs.GetFloat("BGMVolume", 0.3f);

        bgmSource.clip = clip;
        bgmSource.loop = true;
        bgmSource.Play();
    }

    public void PlayForestBGM()
    {
        PlayBGM(forestBGM);
    }

    public void PlayMansionBGM()
    {
        PlayBGM(mansionBGM);
    }

    public void PlayMazeBGM()
    {
        PlayBGM(mazeBGM);
    }

    public void PlayBattleBGM()
    {
        PlayBGM(battleBGM);
    }

    public void PlayBossBGM()
    {
        PlayBGM(bossBGM);
    }

    public void PlayGameOverBGM()
    {
        PlayBGM(gameOverBGM);

        if (bgmSource != null)
        {
            bgmSource.loop = false;
        }
    }


    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    public void SetBGMVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (bgmSource != null)
            bgmSource.volume = volume;

        PlayerPrefs.SetFloat("BGMVolume", volume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (sfxSource != null)
            sfxSource.volume = volume;

        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }

    private void Awake()
    {
        // BGM과 SFX가 같은 AudioSource를 사용하는지 확인
        if (bgmSource != null &&
            sfxSource != null &&
            bgmSource == sfxSource)
        {
            Debug.LogError(
                "[AudioManager] BGM과 SFX가 동일한 AudioSource에 연결되어 있습니다!",
                this
            );
        }

        // 저장된 볼륨 적용
        LoadVolumeSettings();
    }

    public void LoadVolumeSettings()
    {
        float bgmVolume = PlayerPrefs.GetFloat("BGMVolume", 0.3f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.7f);

        if (bgmSource != null)
            bgmSource.volume = bgmVolume;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;

        Debug.Log("[볼륨 적용] BGM: " + bgmVolume
            + " / SFX: " + sfxVolume);
    }
}
