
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

    void Start()
    {
        inventoryPanel.SetActive(false);
    }

    public void OpenInventory()
    {
        inventoryPanel.SetActive(true);
        itemDescriptionText.text = "아이템을 선택해 주세요.";

        UpdateItemList();
    }

    public void CloseInventory()
    {
        inventoryPanel.SetActive(false);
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
            itemListText.text = "보유한 아이템이 없습니다.";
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

            button.onClick.AddListener(() =>
            {
                SelectItem(itemName);
            });
        }
    }

    public void SelectItem(string itemName)
    {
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

            default:
                itemDescriptionText.text =
                    itemName + "\n\n설명이 없는 아이템입니다.";
                break;
        }
    }
}
