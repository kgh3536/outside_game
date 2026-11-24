
using System.Collections.Generic;
using UnityEngine;

public static class SaveMapper
{
    // 현재 게임 상태 저장
    public static SaveDto Capture(
        PlayerStatus player,
        InventoryManager inventory,
        RoomManager roomManager)
    {
        SaveDto data = new SaveDto();

        data.currentHP = player.currentHP;
        data.playerLevel = player.playerLevel;
        data.currentExp = player.currentExp;
        data.expToNextLevel = player.expToNextLevel;

        data.items = new List<string>(inventory.items);

        // 장소와 스토리 진행 기록
        roomManager.CaptureRoomState(data);

        return data;
    }

    // 저장 데이터 검증
    public static bool ValidateBasicData(
        SaveDto data,
        PlayerStatus player)
    {
        if (data == null || player == null)
            return false;

        if (data.version != 1)
            return false;

        if (data.currentHP < 0 ||
            data.currentHP > player.maxHP)
            return false;

        if (data.playerLevel < 1 ||
            data.playerLevel > 999 ||
            data.currentExp < 0 ||
            data.expToNextLevel <= 0 ||
            data.currentExp >= data.expToNextLevel)
            return false;

        if (data.items == null)
            return false;

        foreach (string item in data.items)
        {
            if (string.IsNullOrWhiteSpace(item))
                return false;
        }

        if (data.completedInspectActions == null)
            return false;

        HashSet<string> inspected =
            new HashSet<string>();

        foreach (string action in data.completedInspectActions)
        {
            if (string.IsNullOrWhiteSpace(action) ||
                !inspected.Add(action))
                return false;
        }

        return true;
    }

    // 플레이어 및 인벤토리 복원
    public static void RestorePlayerAndInventory(
        SaveDto data,
        PlayerStatus player,
        InventoryManager inventory)
    {
        // 플레이어 성장 상태
        player.currentHP = data.currentHP;
        player.playerLevel = data.playerLevel;
        player.currentExp = data.currentExp;
        player.expToNextLevel = data.expToNextLevel;

        // HP 및 레벨 UI 갱신
        player.RefreshStatusUI();

        // 아이템 목록 복원
        inventory.items.Clear();
        inventory.items.AddRange(data.items);

        Debug.Log("플레이어 및 인벤토리 복원 완료");
    }
}
