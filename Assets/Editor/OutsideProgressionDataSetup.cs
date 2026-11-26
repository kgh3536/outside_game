#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>기존 RoomManager의 원본 대사와 목적지를 SO 에셋으로 한 번 옮기는 에디터 도구.</summary>
public static class OutsideProgressionDataSetup
{
    [MenuItem("OUTSIDE/Generate Progression Data From Existing Game")]
    public static void Create()
    {
        const string folder = "Assets/Resources";
        if (!AssetDatabase.IsValidFolder(folder))
            AssetDatabase.CreateFolder("Assets", "Resources");

        const string assetPath = "Assets/Resources/OutsideProgressionData.asset";
        if (AssetDatabase.LoadAssetAtPath<OutsideProgressionData>(assetPath) != null)
        {
            Debug.LogWarning("이미 Progression Data 에셋이 있습니다. 중복 생성을 막기 위해 종료했습니다.");
            Selection.activeObject = AssetDatabase.LoadAssetAtPath<OutsideProgressionData>(assetPath);
            return;
        }
        OutsideProgressionData data = ScriptableObject.CreateInstance<OutsideProgressionData>();
        data.mazeBossStartCount = 25;
        data.mazeWarningBeforeBoss = 3;
        data.mazeBossRoom = FindRoom("MazeBossRoom");
        data.mazeExitRoom = FindRoom("MazeExit");
        data.mazeFairyRoom = FindRoom("MazeFairyEncounter");
        data.mansionToMazeRoom = FindRoom("MazeEntrance");
        data.mazeWarningDialogues = new string[]
                {
                    "* 미궁을 한참 걷던 중, 멀리서 희미한 빛이 보였다.",
                    "유나: 저 빛은 뭐지...?",
                    "* 차가운 바람이 미궁 깊은 곳에서 불어왔다.",
                    "유나: 혹시... 출구가 가까워진 걸까?"
                };
        data.bossIntroductionDialogues = new string[]
            {
                "* 미궁의 끝에 거대한 철문이 나타났다.",
                "유나: 저기가... 출구인가?",
                "* 하지만 철문 앞에는 거대한 형체가 서 있었다.",
                "* 그것은 마치 누군가의 접근을 기다리고 있었던 것처럼 움직이지 않았다.",
                "유나: 당신이 이 미궁의 수호자야...?",
                "* 수호자가 천천히 유나를 향해 돌아섰다.",
                "* 미궁의 최종 보스가 나타났다!"
            };
        data.bossVictoryDialogues = new string[]
            {
            "* 미궁의 수호자가 마침내 무너졌다.",
            "유나: \"하아... 드디어 쓰러뜨렸어.\"",
            "* 미궁을 뒤덮었던 불길한 기운이 사라졌다.",
            "* 유나는 숨을 고른 뒤 거대한 철문 앞으로 다가갔다.",
            "유나: \"이 문을 열면... 정말 밖으로 나갈 수 있는 걸까?\""
            };
        data.mazeDoorOpeningDialogues = new string[]
            {
                "* 유나는 거대한 철문 앞에 섰다.",
                "유나: \"이 문만 지나가면...\"",
                "* 유나는 조심스럽게 철문에 손을 가져갔다.",
                "* 그 순간, 철문 안쪽에서 낮은 진동이 느껴졌다.",
                "유나: \"어...?\"",
                "* 쿠구구구궁...",
                "* 무거운 철문이 천천히 양옆으로 열리기 시작했다.",
                "* 문 너머는 짙은 안개에 가려져 아무것도 보이지 않는다.",
                "유나: \"대체... 이 너머에는 뭐가 있는 거지?\""
            };
        data.mazeDoorPassageDialogues = new string[]
            {
                "* 유나는 조심스럽게 열린 철문을 통과했다.",
                "* 차가운 바람이 얼굴을 스쳐 지나간다.",
                "유나: \"여긴... 어디지?\"",
                "* 주변은 짙은 안개로 뒤덮여 있다.",
                "* 그 순간, 안개 너머에서 작은 빛이 반짝였다.",
                "유나: \"...누구 있어?\""
            };
        data.fairyEndingDialogues = new string[]
            {
                "* 안개 너머에서 작은 빛이 모습을 드러냈다.",
                "* 빛 속에는 날개를 가진 요정의 실루엣이 보였다.",
                "유나: \"당신은... 누구세요?\"",
                "요정: \"...이정도면 훌륭한데..?\"",
                "요정: \"....앞날이 어떻게 될진 모르겠지만, 만족해.\"",
                "요정: \"좋아, 이방인. 따라오라고.\""
            };
        data.mansionExitDialogues = new string[]
                {
                    "* 유나는 열린 출구를 향해 걸어갔다.",
                    "* 차가운 바람이 얼굴을 스친다.",
                    "유나: \"드디어 밖이야...\"",
                    "* 하지만 저택 밖에는 끝없이 이어지는 미궁이 있었다.",
                    "유나: \"...여긴 또 어디야?\""
                };
        var routes = new List<OutsideRouteOverride>();
        AddRoute(routes, RoomManager.RoomType.BeyondDoor, "앞으로", "UpstairsLanding");
        AddRoute(routes, RoomManager.RoomType.UpstairsLanding, "앞으로", "MansionStudy");
        AddRoute(routes, RoomManager.RoomType.MansionBasementEntrance, "앞으로", "MansionGeneratorRoom");
        AddRoute(routes, RoomManager.RoomType.MansionStudy, "뒤로가기", "UpstairsLanding");
        AddRoute(routes, RoomManager.RoomType.MansionBathroom, "뒤로가기", "UpstairsLanding");
        AddRoute(routes, RoomManager.RoomType.UpstairsLanding, "뒤로가기", "BeyondDoor");
        AddRoute(routes, RoomManager.RoomType.MansionHallway, "뒤로가기", "BeyondDoor");
        AddRoute(routes, RoomManager.RoomType.MansionBasementEntrance, "뒤로가기", "MansionHallway");
        AddRoute(routes, RoomManager.RoomType.MansionGeneratorRoom, "뒤로가기", "MansionHallway");
        AddRoute(routes, RoomManager.RoomType.MansionExitDoor, "뒤로가기", "MansionHallway");
        AddRoute(routes, RoomManager.RoomType.MansionHallway, "왼쪽", "MansionExitDoor");
        AddRoute(routes, RoomManager.RoomType.MansionHallway, "오른쪽", "MansionGeneratorRoom");
        AddRoute(routes, RoomManager.RoomType.BeyondDoor, "오른쪽", "MansionHallway");
        AddRoute(routes, RoomManager.RoomType.UpstairsLanding, "오른쪽", "MansionBathroom");
        data.routeOverrides = routes.ToArray();
        AssetDatabase.CreateAsset(data, assetPath);
        AssetDatabase.SaveAssets();
        Selection.activeObject = data;
        Debug.Log("SO created at " + assetPath + ". RoomManager Inspector의 Progression Data에 연결하세요.");
    }

    private static RoomData FindRoom(string roomId)
    {
        foreach (string guid in AssetDatabase.FindAssets("t:RoomData"))
        {
            var candidate = AssetDatabase.LoadAssetAtPath<RoomData>(AssetDatabase.GUIDToAssetPath(guid));
            if (candidate != null && candidate.roomID == roomId)
                return candidate;
        }
        Debug.LogWarning("RoomData를 찾지 못했습니다: " + roomId);
        return null;
    }

    private static void AddRoute(List<OutsideRouteOverride> routes, RoomManager.RoomType source, string direction, string targetRoomID)
    {
        RoomData target = FindRoom(targetRoomID);
        if (target == null) return;
        routes.Add(new OutsideRouteOverride { fromRoom = source, direction = direction, targetRoom = target });
    }
}
#endif
