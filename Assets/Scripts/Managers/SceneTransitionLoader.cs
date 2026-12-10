using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransitionLoader : MonoBehaviour
{
    [Header("로딩 화면")]
    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private TMP_Text loadingText;

    private bool isLoading;
    public bool IsLoading => isLoading;

    public bool TryLoadScene(string sceneName)
    {
        if (isLoading)
            return false;

        if (string.IsNullOrWhiteSpace(sceneName) ||
            !Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError("씬을 찾을 수 없습니다: " + sceneName);
            return false;
        }

        // StartCoroutine은 첫 yield까지 즉시 진행한다.
        StartCoroutine(LoadSceneCoroutine(sceneName));
        return true;
    }

    // 이미 LoadScene()을 사용하던 코드와의 호환용
    public void LoadScene(string sceneName)
    {
        TryLoadScene(sceneName);
    }

    public void ReloadCurrentScene()
    {
        TryLoadScene(SceneManager.GetActiveScene().name);
    }

    private IEnumerator LoadSceneCoroutine(string sceneName)
    {
        isLoading = true;
        Time.timeScale = 1f;

        if (loadingPanel != null)
            loadingPanel.SetActive(true);

        if (loadingText != null)
            loadingText.text = "LOADING...";

        // 로딩 UI를 먼저 한 번 렌더링한다.
        yield return null;

        AsyncOperation operation =
            SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);

        if (operation == null)
        {
            Debug.LogError("비동기 씬 로딩을 시작하지 못했습니다: " + sceneName);
            if (loadingPanel != null)
                loadingPanel.SetActive(false);
            isLoading = false;
            yield break;
        }

        while (!operation.isDone)
        {
            if (loadingText != null)
            {
                float progress = Mathf.Clamp01(operation.progress / 0.9f);
                loadingText.text = $"LOADING... {progress * 100f:0}%";
            }
            yield return null;
        }
    }
}
