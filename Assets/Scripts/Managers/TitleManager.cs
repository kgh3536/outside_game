using UnityEngine;

public class TitleManager : MonoBehaviour
{
    // "시작할 게임 씬 이름"
    [SerializeField]
    private string gameSceneName;

    [Header("씬 전환")]
    [SerializeField] private SceneTransitionLoader sceneTransitionLoader;

    // 시작하기 버튼
    public void StartGame()
    {
        if (string.IsNullOrWhiteSpace(gameSceneName))
        {
            Debug.LogError("게임 씬 이름이 설정되지 않았습니다.");
            return;
        }

        if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            Debug.LogError("게임 씬을 찾을 수 없습니다: " + gameSceneName);
            return;
        }

        if (sceneTransitionLoader == null)
        {
            Debug.LogError("SceneTransitionLoader가 연결되지 않았습니다.");
            return;
        }

        sceneTransitionLoader.TryLoadScene(gameSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("게임을 종료합니다.");

        Application.Quit();
    }
}