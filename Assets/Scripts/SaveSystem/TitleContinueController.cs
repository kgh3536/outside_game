
using UnityEngine;

public class TitleContinueController : MonoBehaviour
{
    [Header("이어하기 설정")]
    [SerializeField] private string gameSceneName = "Game";

    [Header("씬 전환")]
    [SerializeField] private SceneTransitionLoader sceneTransitionLoader;

    // Continue 버튼에서 호출
    public void ContinueGame()
    {
        // 저장 파일 존재 여부 확인
        if (!SaveRepository.HasSaveFile())
        {
            Debug.LogWarning(
                "저장 파일이 없어 이어하기를 할 수 없습니다."
            );
            return;
        }

        // 게임 씬이 빌드 목록에 있는지 확인
        if (!Application.CanStreamedLevelBeLoaded(gameSceneName))
        {
            Debug.LogError(
                "게임 씬을 찾을 수 없습니다: " + gameSceneName
            );
            return;
        }

        if (sceneTransitionLoader == null)
        {
            Debug.LogError("SceneTransitionLoader가 연결되지 않았습니다.");
            return;
        }

        if (sceneTransitionLoader.IsLoading)
            return;

        Debug.Log("저장된 게임을 불러옵니다.");

        // 이어하기 요청 기록
        SaveManager.RequestContinue();

        // 일시정지 상태 초기화
        Time.timeScale = 1f;

        // 게임 씬으로 이동
        sceneTransitionLoader.TryLoadScene(gameSceneName);
    }
}
