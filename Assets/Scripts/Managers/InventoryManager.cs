using UnityEngine;
using System.Collections.Generic;

public class InventoryManager : MonoBehaviour
{
    // 플레이어가 보유한 아이템 목록
    public List<string> items = new List<string>();

    public void AddItem(string itemName)
    {
        items.Add(itemName);

        Debug.Log(itemName + "을/(를) 획득했다.");
    }

    // 인벤토리 제거
    public bool RemoveItem(string itemName)
    {
        if (!items.Contains(itemName))
        {
            return false;
        }

        items.Remove(itemName);

        Debug.Log("아이템 사용: " + itemName);
        return true;
    }

    // 아이템 보유 여부 확인
    public bool HasItem(string itemName)
    {
        return items.Contains(itemName);
    }

    public void TestAddHealItem()
    {
        AddItem("반창고");

        Debug.Log("반창고를 얻었다.");
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
