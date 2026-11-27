#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Read-only checks for OUTSIDE progression SO configuration.
/// Does not create or modify scenes, assets or runtime behaviour.
/// </summary>
public static class OutsideProgressionAudit
{
    [MenuItem("OUTSIDE/Validate Progression Data (Read Only)")]
    public static void Validate()
    {
        int errors = 0;
        int warnings = 0;
        var guids = AssetDatabase.FindAssets("t:OutsideProgressionData");
        if (guids.Length == 0)
        {
            Debug.LogError("[OUTSIDE SO 점검] OutsideProgressionData 에셋을 찾지 못했습니다. OUTSIDE > Generate Progression Data From Existing Game 메뉴로 생성하고 RoomManager에 연결하세요.");
            return;
        }
        if (guids.Length > 1)
        {
            warnings++;
            Debug.LogWarning("[OUTSIDE SO 점검] ProgressionData 에셋이 여러 개입니다. 실제 RoomManager가 사용하는 에셋을 확인하세요.");
        }
        var knownIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var id in AssetDatabase.FindAssets("t:RoomData"))
        {
            RoomData room = AssetDatabase.LoadAssetAtPath<RoomData>(AssetDatabase.GUIDToAssetPath(id));
            if (room == null || string.IsNullOrWhiteSpace(room.roomID)) continue;
            if (!knownIds.Add(room.roomID))
            {
                warnings++;
                Debug.LogWarning("[OUTSIDE SO 점검] 중복 RoomData roomID: " + room.roomID);
            }
        }
        foreach (var guid in guids)
        {
            var assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var data = AssetDatabase.LoadAssetAtPath<OutsideProgressionData>(assetPath);
            if (data == null) continue;
            Debug.Log("[OUTSIDE SO 점검] 에셋: " + assetPath);
            if (data.mazeBossStartCount < 1) { errors++; Debug.LogError("[OUTSIDE SO 점검] mazeBossStartCount는 1 이상이어야 합니다.", data); }
            CheckRoom(data.mazeBossRoom, "mazeBossRoom", "MazeBossRoom", knownIds, data, ref errors);
            CheckRoom(data.mazeExitRoom, "mazeExitRoom", "MazeExit", knownIds, data, ref errors);
            CheckRoom(data.mazeFairyRoom, "mazeFairyRoom", "MazeFairyEncounter", knownIds, data, ref errors);
            CheckRoom(data.mansionToMazeRoom, "mansionToMazeRoom", "MazeEntrance", knownIds, data, ref errors);
            CheckDialogues(data.mazeWarningDialogues, "mazeWarningDialogues", data, ref warnings);
            CheckDialogues(data.bossIntroductionDialogues, "bossIntroductionDialogues", data, ref warnings);
            CheckDialogues(data.bossVictoryDialogues, "bossVictoryDialogues", data, ref warnings);
            CheckDialogues(data.mazeDoorOpeningDialogues, "mazeDoorOpeningDialogues", data, ref warnings);
            CheckDialogues(data.mazeDoorPassageDialogues, "mazeDoorPassageDialogues", data, ref warnings);
            CheckDialogues(data.fairyEndingDialogues, "fairyEndingDialogues", data, ref warnings);
            CheckDialogues(data.mansionExitDialogues, "mansionExitDialogues", data, ref warnings);
            if (data.routeOverrides == null || data.routeOverrides.Length == 0)
            {
                warnings++;
                Debug.LogWarning("[OUTSIDE SO 점검] routeOverrides가 비어 있습니다. 일반 이동이 코드 기본 목적지에 의존할 수 있습니다.", data);
            }
            else
            {
                var routeKeys = new HashSet<string>();
                for (int i = 0; i < data.routeOverrides.Length; i++)
                {
                    var route = data.routeOverrides[i];
                    if (route == null || string.IsNullOrWhiteSpace(route.direction) || route.targetRoom == null)
                    {
                        errors++;
                        Debug.LogError("[OUTSIDE SO 점검] routeOverrides[" + i + "]에 누락된 값이 있습니다.", data);
                        continue;
                    }
                    string key = route.fromRoom + "|" + route.direction;
                    if (!routeKeys.Add(key))
                    {
                        warnings++;
                        Debug.LogWarning("[OUTSIDE SO 점검] 중복 이동 조건: " + key, data);
                    }
                    if (!knownIds.Contains(route.targetRoom.roomID) || !Enum.TryParse(route.targetRoom.roomID, true, out RoomManager.RoomType parsed) || !Enum.IsDefined(typeof(RoomManager.RoomType), parsed))
                    {
                        errors++;
                        Debug.LogError("[OUTSIDE SO 점검] 유효하지 않은 이동 목적지: " + route.targetRoom.roomID + " (" + key + ")", data);
                    }
                }
            }
        }
        RoomManager[] managers = UnityEngine.Object.FindObjectsOfType<RoomManager>(true);
        if (managers.Length == 0)
        {
            warnings++;
            Debug.LogWarning("[OUTSIDE SO 점검] 현재 열린 씬에 RoomManager가 없습니다. Game 씬을 열어 다시 검사하세요.");
        }
        foreach (var manager in managers)
        {
            SerializedObject serialized = new SerializedObject(manager);
            SerializedProperty prop = serialized.FindProperty("progressionData");
            if (prop == null || prop.objectReferenceValue == null)
            {
                errors++;
                Debug.LogError("[OUTSIDE SO 점검] RoomManager의 Progression Data 필드가 연결되지 않았습니다.", manager);
            }
        }
        Debug.Log("[OUTSIDE SO 점검] 완료 — 오류 " + errors + "건, 경고 " + warnings + "건. 이 검사는 SO 연결과 기본 유효성만 확인하며, 모든 하드코딩 제거를 보장하지 않습니다.");
    }

    private static void CheckRoom(RoomData room, string field, string expectedId, HashSet<string> knownIds, UnityEngine.Object context, ref int errors)
    {
        if (room == null || room.roomID != expectedId || !knownIds.Contains(room.roomID))
        {
            errors++;
            Debug.LogError("[OUTSIDE SO 점검] " + field + "에는 roomID=" + expectedId + "인 RoomData를 연결해야 합니다.", context);
        }
    }

    private static void CheckDialogues(string[] lines, string field, UnityEngine.Object context, ref int warnings)
    {
        if (lines == null || lines.Length == 0)
        {
            warnings++;
            Debug.LogWarning("[OUTSIDE SO 점검] " + field + "가 비어 있어 코드의 기본 대사를 사용합니다.", context);
            return;
        }
        for (int i = 0; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
            {
                warnings++;
                Debug.LogWarning("[OUTSIDE SO 점검] " + field + "[" + i + "]가 빈 대사입니다.", context);
            }
        }
    }
}
#endif
