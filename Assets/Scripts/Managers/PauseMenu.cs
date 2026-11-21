using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    // "메뉴 패널"
    [SerializeField]
    private GameObject pausePanel;

    // "타이틀 씬"
    [SerializeField]
    private string titleSceneName = "Title";

    private bool isPaused = false;

    // "환경설정 패널"
    [SerializeField]
    private GameObject settingsPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        pausePanel.SetActive(false);

        isPaused = false;
        Time.timeScale = 1f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current != null &&
            Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            // 설정창이 열려 있으면 설정창만 닫기
            if (settingsPanel != null &&
                settingsPanel.activeSelf)
            {
                CloseSettings();
                return;
            }

            // ESC 메뉴 열기 / 닫기
            if (isPaused)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }


    public void PauseGame()
    {
        if (isPaused)
            return;

        isPaused = true;

        pausePanel.SetActive(true);

        Debug.Log(
            "[PauseMenu] Panel 활성화 상태: " +
            pausePanel.activeSelf
        );

        Debug.Log(
            "[PauseMenu] 실제 Hierarchy 활성화 상태: " +
            pausePanel.activeInHierarchy
        );

        Time.timeScale = 0f;
    }


    public void ResumeGame()
    {
        if (!isPaused)
        {
            return;
        }

        isPaused = false;

        pausePanel.SetActive(false);
        CloseSettings();

        // 게임 재개
        Time.timeScale = 1f;
    }

    public void ReturnToTitle()
    {
        // 일시정지 해제
        Time.timeScale = 1f;
        isPaused = false;

        // 타이틀 씬으로 이동
        SceneManager.LoadScene(titleSceneName);
    }

    private void OnDestroy()
    {
        // 일시정지 상태가 다른 씬에 남지 않도록 처리
        Time.timeScale = 1f;
    }

    public void OpenSettings()
    {
        if (!isPaused || settingsPanel == null)
            return;

        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel == null)
            return;

        settingsPanel.SetActive(false);
    }

}
