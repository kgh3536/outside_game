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
    public Sprite spareFuseSprite;
    public Sprite healPotionSprite;
    public Sprite generatorKeySprite;

    [Header("인벤토리 열림 중 잠글 버튼")]
    public UnityEngine.UI.Button[] buttonsToLock;

    private bool[] previousInteractableStates;

    void Start()
    {
        inventoryPanel.SetActive(false);
    }

    private void LockButtons()
    {
        if (buttonsToLock == null) return;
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
        if(previousInteractableStates == null || buttonsToLock == null)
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
        if (useItemButton != null) useItemButton.SetActive(false);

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
        // 목록 스크롤은 ScrollRect / Viewport / Content 설정으로 처리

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
                    "작은 반창고\n\n다친 부분을 치료한다.\nHP 30 회복";
                break;

            case "회복 물약":
                itemDescriptionText.text =
                    "회복 물약\n\n상처를 완화하는 물약이다.\nHP 10 회복";
                break;

            case "예비 퓨즈":
                itemDescriptionText.text =
                    "예비 퓨즈\n\n저택 발전기 수리에 사용할 수 있는 부품이다.";
                break;

            case "발전기실 열쇠":
                itemDescriptionText.text =
                    "발전기실 열쇠\n\n저택 발전기실의 잠긴 문을 여는 열쇠다.";
                break;

            default:
                itemDescriptionText.text =
                    itemName + "\n\n설명이 없는 아이템입니다.";
                break;
        }

        // 회복 아이템만 사용 가능. 퀘스트 아이템은 해당 장소에서 사용됨
        if (useItemButton != null)
            useItemButton.SetActive(itemName == "반창고" || itemName == "회복 물약");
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

            case "예비 퓨즈":
                return spareFuseSprite;

            case "회복 물약":
                return healPotionSprite;

            case "발전기실 열쇠":
                return generatorKeySprite;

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

        if (selectedItemName != "반창고" && selectedItemName != "회복 물약")
            return;

        if (inventoryManager == null || playerStatus == null)
            return;

        if (!inventoryManager.HasItem(selectedItemName))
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
            if (selectedItemName == "회복 물약")
                gameMenuController.BeginPotionTargetSelection();
            else
                gameMenuController.BeginHealTargetSelection();
            return;
        }

        // 기존 독립 인벤토리에서는
        // 현재 사용 기능 유지
        ApplyHealingItemToYuna(selectedItemName);
    }

    public bool ApplyBandageToYuna()
    {
        return ApplyHealingItemToYuna("반창고");
    }

    public bool ApplyHealingItemToYuna(string itemName)
    {
        if (itemName != "반창고" && itemName != "회복 물약")
            return false;

        if (battleManager != null &&
            battleManager.isBattleActive &&
            !battleManager.CanUseBattleItem)
            return false;

        if (inventoryManager == null || playerStatus == null)
            return false;

        if (selectedItemName != itemName || !inventoryManager.HasItem(itemName))
            return false;

        if (playerStatus.currentHP >= playerStatus.maxHP)
            return false;

        int healAmount = itemName == "반창고" ? 30 : 10;
        playerStatus.Heal(healAmount);
        inventoryManager.RemoveItem(itemName);
        Debug.Log($"유나에게 {itemName} 사용");

        selectedItemName = "";
        if (useItemButton != null) useItemButton.SetActive(false);
        if (inventoryPanel != null && inventoryPanel.activeSelf) CloseInventory();

        if (battleManager != null && battleManager.isBattleActive)
            battleManager.OnItemUsed();

        return true;
    }
}
