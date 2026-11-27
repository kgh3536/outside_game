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

    [Header("키 조작 안내")]
    [SerializeField] 
    private TMP_Text bottomHelpText;

    [Header("캐릭터 선택")]
    public GameObject characterTargetButton;

    [Header("상세 스테이터스")]
    public GameObject statusContentPanel;
    public TMP_Text statusInfoText;

    [Header("플레이어 정보")]
    public PlayerStatus playerStatus;

    [Header("회복 물약")]
    public InventoryManager inventoryManager;

    [SerializeField]
    private int potionHealAmount = 10;

    

    [Header("전투 상태 확인")]
    public BattleManager battleManager;



    [Header("다른 메뉴와 충돌 방지")]
    public GameObject settingsPanel;

    [Header("일시정지 메뉴 충돌 방지")]
    [SerializeField]
    private GameObject pausePanel;

    [Header("대사 진행 버튼")]
    [SerializeField] private GameObject nextButton;

    private bool nextButtonWasActive = false;


    // 메뉴 대사창
    public TMP_Text menuDialogueText;

    // 메뉴를 열기 전의 대사 저장
    private string previousDialogueText;

    private bool isMenuOpen = false;
    private float previousTimeScale = 1f;

    // 기존 PausePanel로 전환했는지 확인
    private bool isPauseSubmenuOpen = false;

    public bool IsMenuOpen => isMenuOpen;

    // 회복 아이템의 사용 대상을 선택 중인지 확인
    private bool isChoosingHealTarget = false;
    private string pendingHealingItem = "반창고";

    [Header("메뉴 선택 안내 (선택)")]
    [SerializeField] private TMP_Text selectionGuideText;

    private void ShowSelectionGuide(string message)
    {
        if (selectionGuideText != null)
        {
            selectionGuideText.gameObject.SetActive(!string.IsNullOrEmpty(message));
            selectionGuideText.text = message;
        }
    }


    private void Start()
    {
        // 게임 시작 시 메뉴 숨김
        if (gameMenuPanel != null)
        {
            gameMenuPanel.SetActive(false);

            if (characterTargetButton != null)
            {
                characterTargetButton.SetActive(false);
            }
        }
    }

    private void Update()
    {
        // PausePanel로 전환하는 경우에는 게임 메뉴를 종료하지 않음
        if (isMenuOpen &&
            !isPauseSubmenuOpen &&
            gameMenuPanel != null &&
            !gameMenuPanel.activeInHierarchy)
        {
            CloseMenu();
            return;
        }

        // 키보드가 연결되어 있지 않으면 실행하지 않음
        if (Keyboard.current == null)
            return;

        bool cPressed =
            Keyboard.current.cKey.wasPressedThisFrame;

        bool xPressed =
            Keyboard.current.xKey.wasPressedThisFrame;

        bool escPressed =
            Keyboard.current.escapeKey.wasPressedThisFrame;

        // 1. 게임 메뉴가 열려 있는 경우
        if (isMenuOpen)
        {
            // PausePanel 또는 환경설정 화면에서는
            // C/X 키로 바로 게임을 재개하지 않음
            if (isPauseSubmenuOpen)
            {
                if (cPressed || xPressed)
                {
                    if (settingsPanel != null &&
                        settingsPanel.activeInHierarchy)
                    {
                        settingsPanel.SetActive(false);
                    }
                    else
                    {
                        ReturnToGameMenu();
                    }
                }

                return;
            }

            if (xPressed)
            {
                CloseMenu();
            }
            else if (cPressed)
            {
                BackToGameMenu();
            }

            return;
        }

        // 2. 인벤토리만 따로 열려 있는 경우
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            if (cPressed || xPressed)
            {
                if (inventoryUI != null)
                    inventoryUI.CloseInventory();
                else
                    inventoryPanel.SetActive(false);
            }

            return;
        }

        // 3. 일반 게임 화면에서는 C 키로 메뉴 열기
        // 단, 전투 중에는 열 수 없음.
        if (cPressed && !IsBattleActive())
        {
            OpenMenu();
        }
    }

    // 게임 메뉴 열기
    public void OpenMenu()
    {
        if (pausePanel != null &&
            pausePanel.activeInHierarchy)
        {
            return;
        }
        // 설정 메뉴가 열려 있으면 게임 메뉴 열기 금지
        if (settingsPanel != null &&
            settingsPanel.activeInHierarchy)
        {
            return;
        }

        // 전투 중에는 게임 메뉴를 열 수 없음
        if (IsBattleActive())
        {
            return;
        }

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
                "* X키로 나갈 수 있습니다.";
        }

        // Next 버튼의 기존 활성 상태 저장
        if (nextButton != null)
        {
            nextButtonWasActive = nextButton.activeSelf;
            nextButton.SetActive(false);
        }

        // 메뉴 열기
        gameMenuPanel.SetActive(true);
        isMenuOpen = true;
        ShowSelectionGuide("");

        // 게임 일시정지
        Time.timeScale = 0f;

        // 기본 게임 메뉴 키 안내 표시
        UpdateBottomHelp(false);
    }

    public void OpenSettingsMenu()
    {
        if (!isMenuOpen || isPauseSubmenuOpen)
            return;

        if (gameMenuPanel == null || pausePanel == null)
        {
            Debug.LogWarning(
                "GameMenuPanel 또는 PausePanel 연결을 확인하세요."
            );
            return;
        }

        // 기존 게임 메뉴의 부가 UI 정리
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            else
                inventoryPanel.SetActive(false);
        }

        if (characterTargetButton != null)
            characterTargetButton.SetActive(false);

        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        isChoosingHealTarget = false;

        // GameMenuPanel에서 PausePanel로 전환
        isPauseSubmenuOpen = true;

        gameMenuPanel.SetActive(false);
        pausePanel.SetActive(true);

        Time.timeScale = 0f;
    }

    public void ReturnToGameMenu()
    {
        if (!isMenuOpen || !isPauseSubmenuOpen)
            return;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameMenuPanel != null)
            gameMenuPanel.SetActive(true);

        isPauseSubmenuOpen = false;

        // 아직 메뉴가 열려 있으므로 게임 일시정지 유지
        Time.timeScale = 0f;

        UpdateBottomHelp(false);
    }

    // 게임 화면으로 돌아가기
    public void CloseMenu()
    {
        Debug.Log("[메뉴 닫기] CloseMenu 호출됨");

        isChoosingHealTarget = false;
        pendingHealingItem = "반창고";
        ShowSelectionGuide("");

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

        // 캐릭터 선택 버튼 숨기기
        if (characterTargetButton != null)
            characterTargetButton.SetActive(false);

        // 상세 스테이터스 숨기기
        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        // 게임 메뉴 닫기
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameMenuPanel != null)
            gameMenuPanel.SetActive(false);

        isPauseSubmenuOpen = false;
        isMenuOpen = false;

        if (menuDialogueText != null)
        {
            Debug.Log(
                "[메뉴 닫기] 복구할 대사: " +
                previousDialogueText
            );

            menuDialogueText.text = previousDialogueText;

            Debug.Log(
                "[메뉴 닫기] 복구 후 대사: " +
                menuDialogueText.text
            );
        }
        else
        {
            Debug.LogError(
                "[메뉴 닫기] MenuDialogueText가 연결되지 않았습니다."
            );
        }


        // 게임 시간 복구
        Time.timeScale = previousTimeScale;

        // 게임 메뉴 종료 후 Next 버튼 상태 복원
        if (nextButton != null)
        {
            nextButton.SetActive(nextButtonWasActive);
        }
    }


    // C 키 또는 하위 화면의 '돌아가기' 버튼에 연결
    public void BackToGameMenu()
    {
        if (!isMenuOpen || isPauseSubmenuOpen)
            return;

        bool isInventoryOpen = inventoryPanel != null &&
                               inventoryPanel.activeInHierarchy;

        bool isStatusOpen = statusContentPanel != null &&
                            statusContentPanel.activeInHierarchy;

        bool isTargetSelecting = characterTargetButton != null &&
                                 characterTargetButton.activeInHierarchy;

        // 1. 인벤토리가 열려 있다면 인벤토리 닫기
        if (isInventoryOpen)
        {
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            else
                inventoryPanel.SetActive(false);

            ResetSubmenu();
            return;
        }

        // 2. 스테이터스 정보가 표시 중이라면 정보창 닫기
        if (isStatusOpen)
        {
            statusContentPanel.SetActive(false);

            ResetSubmenu();
            return;
        }

        // 3. 캐릭터 선택 중이라면 선택 상태 종료
        if (isTargetSelecting || isChoosingHealTarget)
        {
            ResetSubmenu();
            return;
        }

        // 4. 하위 메뉴가 아니라면 게임 메뉴 닫기
        CloseMenu();
    }

    private void ResetSubmenu()
    {
        // 캐릭터 선택 버튼 숨기기
        if (characterTargetButton != null)
            characterTargetButton.SetActive(false);

        // 스테이터스 정보창 숨기기
        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        // 선택 상태 초기화
        isChoosingHealTarget = false;
        pendingHealingItem = "반창고";

        // 선택 안내 숨기기
        ShowSelectionGuide("");

        // 게임 메뉴 유지
        if (gameMenuPanel != null)
            gameMenuPanel.SetActive(true);

        // 기본 메뉴 대사 복원
        if (menuDialogueText != null)
        {
            menuDialogueText.text =
                "* 메뉴를 선택해주십시오.\n" +
                "* C키: 이전 / X키: 게임으로 돌아가기";
        }

        // 기본 게임 메뉴 키 안내 복원
        UpdateBottomHelp(false);
    }

    // 메뉴에서 인벤토리 열기
    public void OpenInventoryFromMenu()
    {
        Debug.Log(
            "[인벤토리] 버튼 클릭됨 / 메뉴 상태: " +
            isMenuOpen,
            this
        );

        if (!isMenuOpen)
        {
            Debug.LogWarning(
                "[인벤토리] 게임 메뉴가 열려 있지 않습니다."
            );
            return;
        }

        if (inventoryUI == null || inventoryPanel == null)
        {
            Debug.LogWarning(
                "[인벤토리] InventoryUI 또는 InventoryPanel 연결 누락"
            );
            return;
        }

        // 회복 대상 선택 상태 초기화
        isChoosingHealTarget = false;

        // 캐릭터 선택 버튼 숨기기
        if (characterTargetButton != null)
            characterTargetButton.SetActive(false);

        // 상세 스테이터스 숨기기
        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        // 인벤토리를 메뉴보다 앞에 표시
        inventoryPanel.transform.SetAsLastSibling();

        // 기존 인벤토리 열기
        inventoryUI.OpenInventory();

        // 인벤토리 키 안내 표시
        UpdateBottomHelp(true);

        Debug.Log(
            "[인벤토리] 패널 활성 상태: " +
            inventoryPanel.activeInHierarchy
        );
    }


    public void BeginHealTargetSelection()
    {
        // 게임 메뉴가 열려 있지 않으면 실행하지 않음
        if (!isMenuOpen)
            return;

        // 캐릭터 선택 버튼 연결 확인
        if (characterTargetButton == null)
        {
            Debug.LogWarning(
                "CharacterTargetButton이 연결되지 않았습니다."
            );
            return;
        }

        // 인벤토리 닫기
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            else
                inventoryPanel.SetActive(false);
        }

        // 상세 스테이터스 창 숨기기
        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        // 회복 대상 선택 상태로 변경
        isChoosingHealTarget = true;
        pendingHealingItem = "반창고";

        // 유나 선택 버튼 활성화
        characterTargetButton.SetActive(true);
        ShowSelectionGuide("유나를 선택하세요 (C: 돌아가기)");

        UpdateBottomHelp(true);

        // 안내 문구
        if (menuDialogueText != null)
        {
            menuDialogueText.text =
                "* 반창고를 사용할 캐릭터를 선택하세요.";
        }
    }

    public void BeginPotionTargetSelection()
    {
        if (!isMenuOpen || characterTargetButton == null)
            return;

        if (inventoryPanel != null && inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null) inventoryUI.CloseInventory();
            else inventoryPanel.SetActive(false);
        }
        if (statusContentPanel != null) statusContentPanel.SetActive(false);
        isChoosingHealTarget = true;
        pendingHealingItem = "회복 물약";
        characterTargetButton.SetActive(true);
        ShowSelectionGuide("유나를 선택하세요 (C: 돌아가기)");
        UpdateBottomHelp(true);

        if (menuDialogueText != null)
            menuDialogueText.text = "* 회복 물약을 사용할 캐릭터를 선택하세요.";
    }

    public void OpenStatusSelection()
    {
        isChoosingHealTarget = false;

        // 게임 메뉴가 열려 있지 않으면 실행하지 않음
        if (!isMenuOpen)
            return;

        // 기존 인벤토리가 열려 있다면 닫기
        if (inventoryPanel != null &&
            inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            else
                inventoryPanel.SetActive(false);
        }

        // 상세 스테이터스 창 숨기기
        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        // 유나 캐릭터 선택 버튼 활성화
        if (characterTargetButton != null)
        {
            characterTargetButton.SetActive(true);
        }
        else
        {
            Debug.LogWarning(
                "CharacterTargetButton이 연결되지 않았습니다."
            );
        }

        // 안내 대사 출력
        ShowSelectionGuide("유나를 선택하세요 (C: 돌아가기)");
        UpdateBottomHelp(true);

        if (menuDialogueText != null)
        {
            menuDialogueText.text =
                "* 상태를 확인할 캐릭터를 선택하세요.";
        }
    }


    public void SelectYunaForStatus()
    {
        if (!isMenuOpen)
            return;

        // 회복 아이템 대상 선택 중이라면
        if (isChoosingHealTarget)
        {
            isChoosingHealTarget = false;

            // 유나 선택 버튼 숨기기
            if (characterTargetButton != null)
                characterTargetButton.SetActive(false);

            // 인벤토리에서 선택한 회복 아이템을 유나에게 사용
            string itemUsed = pendingHealingItem;
            bool used = inventoryUI != null &&
                        inventoryUI.ApplyHealingItemToYuna(itemUsed);
            ShowSelectionGuide("");
            UpdateBottomHelp(false);

            if (menuDialogueText != null)
            {
                menuDialogueText.text = used
                    ? $"* 유나가 {itemUsed}을(를) 사용했다."
                    : $"* {itemUsed}을(를) 사용할 수 없습니다.";
            }

            return;
        }

        // 캐릭터 선택 단계인지 확인
        if (characterTargetButton == null ||
            !characterTargetButton.activeInHierarchy)
            return;

        if (playerStatus == null ||
            statusContentPanel == null ||
            statusInfoText == null)
        {
            Debug.LogWarning(
                "스테이터스 정보 연결을 확인하세요."
            );
            return;
        }

        // 캐릭터 선택 버튼 비활성화
        characterTargetButton.SetActive(false);

        // 실제 스테이터스 정보 갱신
        int level = playerStatus.playerLevel;
        int currentHP = playerStatus.currentHP;
        int maxHP = playerStatus.maxHP;
        int exp = playerStatus.currentExp;
        int nextExp = playerStatus.expToNextLevel;

        statusInfoText.text =
            "유나\n\n" +
            "Lv. " + level + "\n\n" +
            "현재 HP : " + currentHP + " / " + maxHP + "\n" +
            "최대 HP : " + maxHP + "\n\n" +
            "EXP : " + exp + " / " + nextExp;

        // 상세 정보 패널 활성화
        statusContentPanel.SetActive(true);
        statusContentPanel.transform.SetAsLastSibling();
        ShowSelectionGuide("C: 돌아가기 / X: 게임으로 돌아가기");
        UpdateBottomHelp(true);

        if (menuDialogueText != null)
        {
            menuDialogueText.text =
                "* 유나의 상태를 확인합니다.";
        }
    }

    private void OnDisable()
    {
        if (isMenuOpen)
        {
            // 메뉴 관리자가 비활성화되더라도
            // 원래 대사 복구
            if (menuDialogueText != null)
                menuDialogueText.text = previousDialogueText;

            Time.timeScale = previousTimeScale;
            isMenuOpen = false;
        }
    }

    private bool IsBattleActive()
    {
        return battleManager != null &&
               battleManager.isBattleActive;
    }


    public void UseHealingPotion()
    {
        // 게임 메뉴에서만 사용
        if (!isMenuOpen)
            return;

        if (playerStatus == null || inventoryManager == null)
        {
            Debug.LogWarning("PlayerStatus 또는 InventoryManager 연결 누락");
            return;
        }

        // 회복 물약 보유 여부 확인
        if (!inventoryManager.HasItem("회복 물약"))
        {
            if (menuDialogueText != null)
                menuDialogueText.text = "* 회복 물약이 없습니다.";

            return;
        }

        // 체력이 가득 찼다면 물약 소비하지 않음
        if (playerStatus.currentHP >= playerStatus.maxHP)
        {
            if (menuDialogueText != null)
                menuDialogueText.text = "* HP가 이미 가득 차 있습니다.";

            return;
        }

        // 회복 물약 1개 소비
        if (!inventoryManager.RemoveItem("회복 물약"))
            return;

        int beforeHP = playerStatus.currentHP;

        // HP 회복
        playerStatus.Heal(potionHealAmount);

        int healedHP = playerStatus.currentHP - beforeHP;

        if (menuDialogueText != null)
        {
            menuDialogueText.text =
                $"* 회복 물약을 사용하여 HP가 {healedHP} 회복되었습니다.";
        }
    }

    private void UpdateBottomHelp(bool isSubMenu)
    {
        if (bottomHelpText == null)
        {
            Debug.LogWarning("[메뉴] Bottom Help Text가 연결되지 않았습니다.");
            return;
        }

        bottomHelpText.text = isSubMenu
            ? "C : 이전 메뉴 / X : 게임으로 돌아가기"
            : "C / X : 게임으로 돌아가기";

        Debug.Log("[메뉴] 키 안내 변경: " + bottomHelpText.text);
    }
}
