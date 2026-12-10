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
        // PausePanel이 처음 활성화될 때 Start()가 실행될 수도 있으므로
        // 여기서 패널을 비활성화하지 않는다.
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
        if (settingsPanel == null)
        {
            Debug.LogError("[PauseMenu] SettingsPanel 연결 누락");
            return;
        }

        if (pausePanel == null || !pausePanel.activeInHierarchy)
        {
            Debug.LogWarning("[PauseMenu] PausePanel이 화면에 표시되지 않습니다.");
            return;
        }

        settingsPanel.SetActive(true);
        // SettingsPanel이 PausePanel과 형제여도 맨 앞으로 표시.
        settingsPanel.transform.SetAsLastSibling();
        Time.timeScale = 0f;
        Debug.Log("[PauseMenu] 음량 설정 화면 열림");
    }

    public void CloseSettings()
    {
        if (settingsPanel == null)
            return;

        settingsPanel.SetActive(false);

        if (pausePanel != null && pausePanel.activeInHierarchy)
            pausePanel.transform.SetAsLastSibling();

        Debug.Log("[PauseMenu] 음량 설정 화면 닫힘");
    }

}
