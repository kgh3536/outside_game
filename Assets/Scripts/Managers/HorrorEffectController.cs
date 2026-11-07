using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HorrorEffectController : MonoBehaviour
{
    // 화면을 어둡게 만드는 이미지
    public Image horrorOverlay;

    // 현재 실행 중인 화면 효과
    private Coroutine currentEffect;

    private void Awake()
    {
        if (horrorOverlay != null)
        {
            // 게임 시작 시 투명하게 설정
            SetAlpha(0f);

            // UI 버튼 클릭을 방해하지 않도록 설정
            horrorOverlay.raycastTarget = false;
        }
    }

    public void PlayFoggyEffect()
    {
        if (horrorOverlay == null)
        {
            Debug.LogWarning("HorrorOverlay가 연결되지 않았습니다.");
            return;
        }

        // 기존 효과가 실행 중이면 중지
        if (currentEffect != null)
        {
            StopCoroutine(currentEffect);
        }

        // 화면 효과 실행
        currentEffect = StartCoroutine(FoggyEffect());
    }

    private IEnumerator FoggyEffect()
    {
        // 첫 번째 깜빡임
        yield return Fade(0.35f, 0.15f);
        yield return Fade(0f, 0.25f);

        yield return new WaitForSecondsRealtime(0.15f);

        // 두 번째 깜빡임
        yield return Fade(0.6f, 0.08f);
        yield return Fade(0f, 0.4f);

        currentEffect = null;
    }

    private IEnumerator Fade(float targetAlpha, float duration)
    {
        float startAlpha = horrorOverlay.color.a;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(elapsed / duration);
            float alpha = Mathf.Lerp(startAlpha, targetAlpha, t);

            SetAlpha(alpha);

            yield return null;
        }

        SetAlpha(targetAlpha);
    }

    private void SetAlpha(float alpha)
    {
        Color color = horrorOverlay.color;
        color.a = alpha;
        horrorOverlay.color = color;
    }

    public void PlayDoorEffect()
    {
        if(horrorOverlay == null)
        {
            if(horrorOverlay == null)
            {
                Debug.LogWarning("HorrorOverlay가 연결되지 않았습니다.");
                return;
            }

            // 기존 효과가 실행 중이라면 중지
            if(currentEffect != null)
            {
                StopCoroutine(currentEffect);
            }
        }
        // 문 개발 효과 시작
        currentEffect = StartCoroutine(DoorEffect());
    }

    private IEnumerator DoorEffect()
    {
        // 빠르게 어두워짐
        yield return Fade(0.8f, 0.22f);

        // 잠시 유지
        yield return new WaitForSecondsRealtime(0.35f);

        // 천천히 밝아짐
        yield return Fade(0f, 0.55f);

        currentEffect = null;
    }
}
