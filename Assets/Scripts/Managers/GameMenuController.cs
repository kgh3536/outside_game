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


    // 메뉴 대사창
    public TMP_Text menuDialogueText;

    // 메뉴를 열기 전의 대사 저장
    private string previousDialogueText;

    private bool isMenuOpen = false;
    private float previousTimeScale = 1f;

    // 기존 PausePanel로 전환했는지 확인
    private bool isPauseSubmenuOpen = false;

    public bool IsMenuOpen => isMenuOpen;

    // 게임 메뉴에 스크립트가 붙어 있어도 전환 중 OnDisable이 실행되지 않도록
    // 게임 메뉴는 활성 상태로 유지한 채 표시와 클릭만 끈다.
    private CanvasGroup menuCanvasGroup;
    private int originalMenuSiblingIndex = -1;

    private void SetGameMenuVisible(bool visible)
    {
        if (gameMenuPanel == null) return;
        if (menuCanvasGroup == null)
        {
            menuCanvasGroup = gameMenuPanel.GetComponent<CanvasGroup>();
            if (menuCanvasGroup == null)
                menuCanvasGroup = gameMenuPanel.AddComponent<CanvasGroup>();
        }
        menuCanvasGroup.alpha = visible ? 1f : 0f;
        menuCanvasGroup.interactable = visible;
        menuCanvasGroup.blocksRaycasts = visible;
    }


    // 회복 아이템의 사용 대상을 선택 중인지 확인
    private bool isChoosingHealTarget = false;
    private bool isChoosingPotionTarget = false;


    private void Start()
    {
        // 최초 화면은 세 패널 모두 닫힌 상태로 시작.
        // PauseMenu.Start()에서는 PausePanel을 숨기지 않는다.
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        if (gameMenuPanel != null)
        {
            // 메뉴 전체 화면 이미지가 대사창 위에 올라오지 않도록 원래 순서를 보존
            originalMenuSiblingIndex = gameMenuPanel.transform.GetSiblingIndex();
            SetGameMenuVisible(true);
            gameMenuPanel.SetActive(false);
        }

        if (characterTargetButton != null)
            characterTargetButton.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        bool cPressed = Keyboard.current.cKey.wasPressedThisFrame;
        bool xPressed = Keyboard.current.xKey.wasPressedThisFrame;

        if (isMenuOpen)
        {
            // 환경설정 -> PausePanel -> GameMenuPanel 순으로 한 단계씩 복귀
            if (isPauseSubmenuOpen)
            {
                if (cPressed || xPressed)
                {
                    if (settingsPanel != null && settingsPanel.activeInHierarchy)
                        settingsPanel.SetActive(false);
                    else
                        ReturnToGameMenu();
                }
                return;
            }

            // 인벤토리, 상태창, 캐릭터 선택 중에는 C/X로 하위 화면만 닫는다.
            if (cPressed || xPressed)
            {
                if (CloseActiveMenuSubpanel())
                    return;

                // 기본 GameMenuPanel에서만 게임으로 복귀
                CloseMenu();
            }
            return;
        }

        // 메뉴가 열려 있지 않을 때 독립 인벤토리 닫기
        if (inventoryPanel != null && inventoryPanel.activeInHierarchy)
        {
            if (cPressed || xPressed)
            {
                if (inventoryUI != null) inventoryUI.CloseInventory();
                else inventoryPanel.SetActive(false);
            }
            return;
        }

        if (cPressed && !IsBattleActive())
            OpenMenu();
    }

    // 하위 화면이 있으면 그것만 닫고, 기본 메뉴는 그대로 유지한다.
    private bool CloseActiveMenuSubpanel()
    {
        bool hadSubpanel =
            (inventoryPanel != null && inventoryPanel.activeInHierarchy) ||
            (statusContentPanel != null && statusContentPanel.activeInHierarchy) ||
            (characterTargetButton != null && characterTargetButton.activeInHierarchy) ||
            isChoosingHealTarget;

        if (!hadSubpanel)
            return false;

        if (inventoryPanel != null && inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null) inventoryUI.CloseInventory();
            else inventoryPanel.SetActive(false);
        }
        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);
        if (characterTargetButton != null)
            characterTargetButton.SetActive(false);

        isChoosingHealTarget = false;
        isChoosingPotionTarget = false;

        if (menuDialogueText != null)
            menuDialogueText.text = "* 메뉴를 선택해주십시오. \n* X키로 나갈 수 있습니다.";

        return true;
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

        // 메뉴 열기
        gameMenuPanel.SetActive(true);
        SetGameMenuVisible(true);
        isMenuOpen = true;

        // 게임 일시정지
        Time.timeScale = 0f;

    }

    public void OpenSettingsMenu()
    {
        if (gameMenuPanel == null || pausePanel == null)
        {
            Debug.LogError("[메뉴] GameMenuPanel 또는 PausePanel 연결 누락");
            return;
        }

        // 버튼을 누를 때 실제 게임 메뉴가 보여야 한다.
        // 기존 isMenuOpen 값만으로 진입을 차단하지 않는다.
        if (!gameMenuPanel.activeInHierarchy)
        {
            Debug.LogWarning("[메뉴] GameMenuPanel이 활성 상태가 아닙니다.");
            return;
        }

        if (inventoryPanel != null && inventoryPanel.activeInHierarchy)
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

        // 상태 변경을 먼저 실행해 Update()의 자동 메뉴 종료를 방지.
        isMenuOpen = true;
        isPauseSubmenuOpen = true;

        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        // PausePanel은 GameMenuPanel의 자식이 아니어야 CanvasGroup으로 숨길 수 있다.
        if (pausePanel.transform.IsChildOf(gameMenuPanel.transform))
        {
            Debug.LogError("[메뉴] PausePanel이 GameMenuPanel의 자식입니다. 두 패널을 같은 Canvas 아래 형제로 옮겨주세요.");
            isPauseSubmenuOpen = false;
            return;
        }
        // SetActive(false)는 GameMenuController 자체를 비활성화할 위험이 있다.
        // CanvasGroup으로 게임 메뉴의 표시/클릭만 숨긴다.
        SetGameMenuVisible(false);
        pausePanel.SetActive(true);
        // pausePanel.transform.SetAsLastSibling();
        Debug.Log($"[메뉴] 전환 후 pauseActive={pausePanel.activeInHierarchy}, managerActive={isActiveAndEnabled}");
        Time.timeScale = 0f;

        Debug.Log("[메뉴] GameMenuPanel -> PausePanel 전환 완료");
    }

    public void ReturnToGameMenu()
    {
        if (gameMenuPanel == null)
        {
            Debug.LogError("[메뉴] GameMenuPanel 연결 누락");
            return;
        }

        // 예전 상태 변수가 어긋나 있어도 실제 화면을 복귀시킨다.
        if (settingsPanel != null)
            settingsPanel.SetActive(false);

        if (pausePanel != null)
            pausePanel.SetActive(false);

        isMenuOpen = true;
        isPauseSubmenuOpen = false;

        gameMenuPanel.SetActive(true);
        SetGameMenuVisible(true);
        if (menuDialogueText != null)
            menuDialogueText.text = "* 메뉴를 선택해주십시오. \n* X키로 나갈 수 있습니다.";
        // 원래 Canvas 순서를 복원해서 대사창 위로 어두운 메뉴 배경이 덮이지 않게 함
        // if (originalMenuSiblingIndex >= 0)
        //    gameMenuPanel.transform.SetSiblingIndex(originalMenuSiblingIndex);
        Time.timeScale = 0f;

        Debug.Log("[메뉴] PausePanel -> GameMenuPanel 복귀 완료");
    }

    // 게임 화면으로 돌아가기
    public void CloseMenu()
    {
        Debug.Log("[메뉴 닫기] CloseMenu 호출됨");

        isChoosingHealTarget = false;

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

        // 닫을 때는 표시 상태를 되돌려 다음 열기에 대비한다.
        SetGameMenuVisible(true);
        isPauseSubmenuOpen = false;
        isMenuOpen = false;
        if (gameMenuPanel != null)
            gameMenuPanel.SetActive(false);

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
        isChoosingPotionTarget = false;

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
        isChoosingPotionTarget = false;

        // 유나 선택 버튼 활성화
        characterTargetButton.SetActive(true);

        // 안내 문구
        if (menuDialogueText != null)
        {
            menuDialogueText.text =
                "* 반창고를 사용할 캐릭터를 선택하세요.";
        }
    }


    // InventoryUI에서 회복 물약을 선택했을 때 호출
    public void BeginPotionTargetSelection()
    {
        if (!isMenuOpen || characterTargetButton == null)
            return;

        if (inventoryPanel != null && inventoryPanel.activeInHierarchy)
        {
            if (inventoryUI != null)
                inventoryUI.CloseInventory();
            else
                inventoryPanel.SetActive(false);
        }

        if (statusContentPanel != null)
            statusContentPanel.SetActive(false);

        isChoosingHealTarget = true;
        isChoosingPotionTarget = true;
        characterTargetButton.SetActive(true);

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

            // 유나에게 반창고 사용
            bool used;
            if (isChoosingPotionTarget)
            {
                isChoosingPotionTarget = false;
                // 기존 회복 물약 처리 함수 사용 (아이템 소모 및 체력 회복)
                bool canUsePotion = inventoryManager != null &&
                                    inventoryManager.HasItem("회복 물약") &&
                                    playerStatus != null &&
                                    playerStatus.currentHP < playerStatus.maxHP;
                if (canUsePotion)
                    UseHealingPotion();
                else if (menuDialogueText != null)
                    menuDialogueText.text = "* 회복 물약을 사용할 수 없습니다.";
                return;
            }

            used = inventoryUI != null &&
                   inventoryUI.ApplyBandageToYuna();

            if (menuDialogueText != null)
            {
                menuDialogueText.text = used
                    ? "* 유나가 반창고를 사용했다."
                    : "* 반창고를 사용할 수 없습니다.";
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
                $"* HP를  {healedHP} 회복했다.";
        }
    }

}
