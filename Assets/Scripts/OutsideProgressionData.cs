using System;
using UnityEngine;

/// <summary>
/// 보스 등장 시점, 주요 목적지 및 장면 대사를 에셋에서 설정할 수 있다.
/// Inspector 에셋을 연결하지 않으면 RoomManager의 기존 동작을 사용한다.
/// </summary>
[Serializable]
public class OutsideRouteOverride
{
    public RoomManager.RoomType fromRoom;
    public string direction;
    public RoomData targetRoom;
}

[CreateAssetMenu(fileName = "OutsideProgressionData", menuName = "OUTSIDE/Progression Data")]
public class OutsideProgressionData : ScriptableObject
{
    [Min(1)] public int mazeBossStartCount = 25;
    [Min(0)] public int mazeWarningBeforeBoss = 3;

    [Header("목적지 - 기존 RoomData 에셋을 연결")]
    public RoomData mazeBossRoom;
    public RoomData mazeExitRoom;
    public RoomData mazeFairyRoom;
    public RoomData mansionToMazeRoom;

    [Header("추가 이동 경로 - From Room + Direction (앞으로/뒤로가기/왼쪽/오른쪽)")]
    public OutsideRouteOverride[] routeOverrides;

    [Header("장면별 대사 - 비워 두면 기존 대사 사용")]
    [TextArea(2, 5)] public string[] mazeWarningDialogues;
    [TextArea(2, 5)] public string[] bossIntroductionDialogues;
    [TextArea(2, 5)] public string[] bossVictoryDialogues;
    [TextArea(2, 5)] public string[] mazeDoorOpeningDialogues;
    [TextArea(2, 5)] public string[] mazeDoorPassageDialogues;
    [TextArea(2, 5)] public string[] fairyEndingDialogues;
    [TextArea(2, 5)] public string[] mansionExitDialogues;
}
