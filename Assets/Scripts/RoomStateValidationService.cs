using System;
using System.Collections.Generic;

// RoomManager의 저장 데이터 유효성 검사 및 조사 목록 복사 책임을 분리합니다.
// SaveDto의 필드/버전과 SaveManager의 호출 방식은 변경하지 않습니다.
public static class RoomStateValidationService
{
    public static bool TryValidate(
        SaveDto data,
        Func<string, bool> canRestore,
        Func<string, bool> roomExists,
        Func<string, bool> unsupportedRoom,
        out string error)
    {
        if (data == null)
        {
            error = "복원할 데이터가 없습니다.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(data.roomID) ||
            canRestore == null || !canRestore(data.roomID))
        {
            error = "복원을 지원하지 않는 장소입니다.";
            return false;
        }

        if (roomExists == null || !roomExists(data.roomID))
        {
            error = "잘못된 저장 장소 또는 RoomData가 없습니다: " + data.roomID;
            return false;
        }

        if (unsupportedRoom != null && unsupportedRoom(data.roomID))
        {
            error = "현재 복원을 지원하지 않는 장소입니다.";
            return false;
        }

        if (data.completedInspectActions == null)
        {
            error = "조사 기록이 없습니다.";
            return false;
        }

        error = null;
        return true;
    }

    public static List<string> CopyInspectActions(IEnumerable<string> actions)
    {
        return actions == null ? new List<string>() : new List<string>(actions);
    }

    public static HashSet<string> RestoreInspectActions(IEnumerable<string> actions)
    {
        return actions == null ? new HashSet<string>() : new HashSet<string>(actions);
    }
}
