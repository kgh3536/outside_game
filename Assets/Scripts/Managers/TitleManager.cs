using UnityEngine;
using UnityEngine.SceneManagement;

public class TitleManager : MonoBehaviour
{
    // "시작할 게임 씬 이름"
    [SerializeField]
    private string gameSceneName;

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

        SceneManager.LoadScene(gameSceneName);
    }

    public void ExitGame()
    {
        Debug.Log("게임을 종료합니다.");

        Application.Quit();
    }
}
