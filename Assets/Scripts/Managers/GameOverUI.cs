using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverUI : MonoBehaviour
{
    [Header("게임 오버 패널")]
    [SerializeField] private GameObject gameOverPanel;

    [Header("타이틀 씬 이름")]
    [SerializeField] private string titleSceneName = "Title";

    void Awake()
    {
        // 게임 시작 시 게임 오버 화면 숨기기
        if (gameOverPanel != null)
        {
            gameOverPanel.SetActive(false);
        }
    }

    // 게임 오버 화면 표시
    public void ShowGameOver()
    {
        if (gameOverPanel == null)
        {
            Debug.LogError(
                "GameOverPanel이 연결되지 않았습니다."
            );
            return;
        }

        gameOverPanel.SetActive(true);
    }

    // 다시 시작
    public void RestartGame()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(
            SceneManager.GetActiveScene().name
        );
    }

    // 타이틀로 돌아가기
    public void ReturnToTitle()
    {
        Time.timeScale = 1f;

        SceneManager.LoadScene(titleSceneName);
    }
}
