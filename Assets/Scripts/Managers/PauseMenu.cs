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


    [SerializeField]
    private GameObject inventoryPanel;

    // "환경설정 패널"
    [SerializeField]
    private GameObject settingsPanel;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        isPaused = false;
    }


    public void PauseGame()
    {
        // 이미 일시정지 메뉴가 열려 있다면
        if (isPaused)
            return;

        // 인벤토리가 열려 있다면 ESC 메뉴 차단
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            return;
        }

        // 다른 메뉴가 없을 때만 일시정지
        isPaused = true;

        pausePanel.SetActive(true);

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

    public void OpenSettings()
    {
        if (pausePanel == null ||
            !pausePanel.activeInHierarchy ||
            settingsPanel == null)
        {
            return;
        }

        settingsPanel.SetActive(true);
    }

    public void CloseSettings()
    {
        if (settingsPanel == null)
            return;

        settingsPanel.SetActive(false);
    }

}
