using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    public InventoryManager inventoryManager;
    public GameObject inventoryPanel;

    public TMP_Text itemListText;
    public TMP_Text itemDescriptionText;

    // 아이템 버튼 생성용
    public Transform itemContainer;
    public GameObject itemButtonPrefab;

    public PlayerStatus playerStatus;

    public BattleManager battleManager;

    [Header("게임 메뉴 연결")]
    public GameMenuController gameMenuController;

    public GameObject useItemButton;
    private string selectedItemName = "";

    [Header("아이템 이미지")]
    public Sprite oldDaggerSprite;
    public Sprite returnAmuletSprite;
    public Sprite bandageSprite;

    [Header("인벤토리 열림 중 잠글 버튼")]
    public UnityEngine.UI.Button[] buttonsToLock;

    private bool[] previousInteractableStates;

    void Start()
    {
        inventoryPanel.SetActive(false);
    }

    private void LockButtons()
    {
        previousInteractableStates = new bool[buttonsToLock.Length];

        for(int i = 0; i < buttonsToLock.Length; i++)
        {
            if (buttonsToLock[i] == null)
            {
                continue;
            }

            previousInteractableStates[i] = buttonsToLock[i].interactable;

            buttonsToLock[i].interactable = false;
        }
    }

    private void UnlockButtons()
    {
        if(previousInteractableStates == null)
        {
            return;
        }

        for(int i = 0; i < buttonsToLock.Length; i++)
        {
            if (buttonsToLock[i] == null)
            {
                continue;
            }
            buttonsToLock[i].interactable = previousInteractableStates[i];
        }

        previousInteractableStates = null;
    }

    public void OpenInventory()
    {
        if (inventoryPanel.activeSelf)
        {
            return;
        }

        LockButtons();

        selectedItemName = "";
        useItemButton.SetActive(false);

        inventoryPanel.SetActive(true);

        inventoryPanel.transform.SetAsLastSibling();
        itemDescriptionText.text = "아이템을 선택해 주세요.";

        UpdateItemList();
    }

    public void CloseInventory()
    {
        inventoryPanel.SetActive(false);

        UnlockButtons();
    }

    void UpdateItemList()
    {
        // 기존에 생성된 버튼 제거
        foreach (Transform child in itemContainer)
        {
            Destroy(child.gameObject);
        }

        // 기존 텍스트 목록은 중복 표시하지 않음
        itemListText.text = "";

        if (inventoryManager.items.Count == 0)
        {
            itemListText.text = "";

            itemDescriptionText.text = "보유한 아이템이 없습니다.";

            useItemButton.SetActive(false);
            return;
        }

        // 아이템마다 버튼 생성
        foreach (string item in inventoryManager.items)
        {
            string itemName = item;

            GameObject newButton =
                Instantiate(itemButtonPrefab, itemContainer);

            TMP_Text buttonText =
                newButton.GetComponentInChildren<TMP_Text>();

            buttonText.text = itemName;

            Button button = newButton.GetComponent<Button>();

            Image itemIcon = newButton.transform.Find("ItemIcon")?.GetComponent<Image>();

            if (itemIcon != null)
            {
                Sprite sprite = GetItemSprite(itemName);

                itemIcon.sprite = sprite;
                itemIcon.enabled = sprite != null;
            }

            button.onClick.AddListener(() =>
            {
                SelectItem(itemName);
            });
        }
    }

    public void SelectItem(string itemName)
    {
        selectedItemName = itemName;

        // 아이템을 가지고 있는지 확인
        if (!inventoryManager.HasItem(itemName))
        {
            itemDescriptionText.text =
                "아이템을 가지고 있지 않습니다.";
            return;
        }

        switch (itemName)
        {
            case "낡은 단검":
                itemDescriptionText.text =
                    "낡은 단검\n\n" +
                    "오래되고 녹슨 단검이다.\n" +
                    "누군가 사용했던 흔적이 남아 있다.";
                break;

            case "귀환의 부적":
                itemDescriptionText.text =
                    "귀환의 부적\n\n" +
                    "낡은 나침반 문양이 새겨진 부적이다. \n" +
                    "깊은 숨에서 사용하면 갈림길로 즉시 돌아간다.";
                break;

            case "반창고":
                itemDescriptionText.text =
                    "작은 반창고 \n\n" +
                    "다친 부분을 치료한다. \n" +
                    "HP 30 회복";
                break;

            default:
                itemDescriptionText.text =
                    itemName + "\n\n설명이 없는 아이템입니다.";
                break;
        }

        // 반창고를 선택했을 때만 사용 버튼 활성화
        useItemButton.SetActive(itemName == "반창고");
    }

    private Sprite GetItemSprite(string itemName)
    {
        switch (itemName)
        {
            case "낡은 단검":
                return oldDaggerSprite;

            case "귀환의 부적":
                return returnAmuletSprite;

            case "반창고":
                return bandageSprite;

            default:
                return null;
        }
    }

    public void UseSelectedItem()
    {
        // 전투 중에는 자신의 턴일 때만 아이템 사용 가능
        if (battleManager != null &&
            battleManager.isBattleActive &&
            !battleManager.CanUseBattleItem)
        {
            return;
        }

        // 반창고를 선택했는지 확인
        if (selectedItemName != "반창고")
            return;

        if (inventoryManager == null || playerStatus == null)
            return;

        // 반창고 보유 여부 확인
        if (!inventoryManager.HasItem("반창고"))
            return;

        // HP가 가득 찼다면 사용하지 않음
        if (playerStatus.currentHP >= playerStatus.maxHP)
        {
            itemDescriptionText.text =
                "HP가 이미 가득 차 있습니다.";
            return;
        }

        // C키 게임 메뉴에서 사용 중이라면
        // 회복 대상 선택 단계로 이동
        if (gameMenuController != null &&
            gameMenuController.IsMenuOpen)
        {
            gameMenuController.BeginHealTargetSelection();
            return;
        }

        // 기존 독립 인벤토리에서는
        // 현재 사용 기능 유지
        ApplyBandageToYuna();
    }

    public bool ApplyBandageToYuna()
    {
        if (battleManager != null &&
            battleManager.isBattleActive &&
            !battleManager.CanUseBattleItem)
        {
            return false;
        }

        if (inventoryManager == null || playerStatus == null)
            return false;

        // 대상 선택 전에는 사용되지 않도록 확인
        if (selectedItemName != "반창고")
            return false;

        if (!inventoryManager.HasItem("반창고"))
            return false;

        if (playerStatus.currentHP >= playerStatus.maxHP)
            return false;

        // HP 30 회복
        playerStatus.Heal(30);

        // 반창고 1개 제거
        inventoryManager.RemoveItem("반창고");

        Debug.Log("유나에게 반창고를 사용했다.");

        // 선택 초기화
        selectedItemName = "";

        if (useItemButton != null)
            useItemButton.SetActive(false);

        // 인벤토리가 열려 있다면 닫기
        if (inventoryPanel != null && inventoryPanel.activeSelf)
            CloseInventory();

        // 전투 중이라면 기존 반격 처리 유지
        if (battleManager != null &&
            battleManager.isBattleActive)
        {
            battleManager.OnItemUsed();
        }

        return true;
    }
}
