using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class GameMenuController : MonoBehaviour
{
    [Header("게임 메뉴")]
    public GameObject gameMenuPanel;

    [Header("기존 인벤토리")]
    public GameObject inventoryPanel;
    public InventoryUI inventoryUI;

    // 메뉴 대사창
    public TMP_Text menuDialogueText;

    // 메뉴를 열기 전의 대사 저장
    private string previousDialogueText;

    private bool isMenuOpen = false;
    private float previousTimeScale = 1f;

    private void Start()
    {
        // 게임 시작 시 메뉴 숨김
        if (gameMenuPanel != null)
        {
            gameMenuPanel.SetActive(false);
        }
    }

    private void Update()
    {
        // 키보드가 연결되어 있지 않으면 실행하지 않음
        if (Keyboard.current == null)
            return;

        bool escPressed =
            Keyboard.current.escapeKey.wasPressedThisFrame;

        bool xPressed =
            Keyboard.current.xKey.wasPressedThisFrame;

        // 1. 게임 메뉴가 열려 있는 경우
        if (isMenuOpen)
        {
            // Esc 또는 X로 게임 화면 복귀
            if (escPressed || xPressed)
            {
                CloseMenu();
            }

            return;
        }

        // 2. 인벤토리만 따로 열려 있는 경우
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            if (escPressed || xPressed)
            {
                if (inventoryUI != null)
                    inventoryUI.CloseInventory();
                else
                    inventoryPanel.SetActive(false);
            }

            return;
        }

        // 3. 일반 게임 화면에서는 Esc로 메뉴 열기
        if (escPressed)
        {
            OpenMenu();
        }
    }

    // 게임 메뉴 열기
    public void OpenMenu()
    {
        if (gameMenuPanel == null)
        {
            Debug.LogWarning(
                "GameMenuPanel이 연결되지 않았습니다."
            );
            return;
        }

        if (isMenuOpen)
            return;

        // 인벤토리만 열려 있다면 메뉴를 중복으로 열지 않음
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
            return;

        previousTimeScale = Time.timeScale;

        // 메뉴를 열기 전 대사 저장
        if (menuDialogueText != null)
        {
            previousDialogueText = menuDialogueText.text;

            // 게임 메뉴 안내 대사 표시
            menuDialogueText.text =
                "* 메뉴를 선택해주십시오. \n" +
                "* Esc 또는 X로 나갈 수 있습니다.";
        }

        // 메뉴 열기
        gameMenuPanel.SetActive(true);
        isMenuOpen = true;

        // 게임 일시정지
        Time.timeScale = 0f;

    }

    // 게임 화면으로 돌아가기
    public void CloseMenu()
    {
        if (!isMenuOpen)
            return;

        // 인벤토리가 열려 있다면 함께 닫기
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            else
                inventoryPanel.SetActive(false);
        }

        // 메뉴 닫기
        gameMenuPanel.SetActive(false);
        isMenuOpen = false;

        // 기존 게임 대사 복구
        if (menuDialogueText != null)
        {
            menuDialogueText.text = previousDialogueText;
        }

        // 게임 시간 복구
        Time.timeScale = previousTimeScale;
    }

    // 메뉴에서 인벤토리 열기
    public void OpenInventoryFromMenu()
    {
        if (!isMenuOpen)
            return;

        if (inventoryUI == null || inventoryPanel == null)
        {
            Debug.LogWarning(
                "인벤토리가 연결되지 않았습니다."
            );
            return;
        }

        // 인벤토리가 메뉴보다 앞에 나타나도록 설정
        inventoryPanel.transform.SetAsLastSibling();

        inventoryUI.OpenInventory();
    }

    private void OnDisable()
    {
        // 메뉴를 연 상태에서 컴포넌트가 비활성화되는 경우
        if (isMenuOpen)
        {
            Time.timeScale = previousTimeScale;
            isMenuOpen = false;
        }
    }
}
