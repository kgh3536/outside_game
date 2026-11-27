using System;
using System.Collections.Generic;

// 저장 가능 여부와 장소 검증만 담당하는 순수 C# 서비스.
// 실제 파일 입출력은 기존 SaveManager/SaveRepository가 담당한다.
public static class RoomSavePolicy
{
    private static readonly HashSet<string> SupportedRoomIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
    {
        "ForestPath", "ForestCrossroad", "ForestLeft", "OldCabin", "ForestDoor", "CabinEntrance",
        "BeyondDoor", "MansionStudy", "UpstairsLanding", "MansionHallway", "MansionBathroom",
        "MansionBasementEntrance", "MansionGeneratorRoom", "MazeEntrance"
    };

    public static bool CanRestoreRoom(string roomId, Func<string, bool> roomExists)
    {
        return !string.IsNullOrWhiteSpace(roomId)
               && SupportedRoomIds.Contains(roomId)
               && roomExists != null && roomExists(roomId);
    }

    public static bool CanSave(string roomId, Func<string, bool> canRestoreRoom,
        bool inBattle, bool eventInProgress)
    {
        return canRestoreRoom != null && canRestoreRoom(roomId)
               && !inBattle && !eventInProgress;
    }
}
