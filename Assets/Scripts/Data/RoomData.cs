using UnityEngine;

[CreateAssetMenu(
    fileName = "NewRoom",
    menuName = "OUTSIDE/Room Data"
)]

public class RoomData : ScriptableObject
{
    // 장소 정보
    public string roomID;

    // 배경
    public Sprite background;

    // 추가 배경
    public Sprite alternateBackgruond;

    // 기본 대사
    [TextArea(2, 5)]
    public string defaultDialogue;

    // 이동 선택지
    public RoomChoice[] choices;

    // 장소 이벤트
    public RoomEventType roomEvent;

    // 추가 배경
    public Sprite alternateBackground;
}

public enum RoomEventType
{
    None,
    FoggyStory,
    RandomEncounter,
    CabinClue,
    ForestDoor,
    CrossroadClue,

    BeyondDoorStory
}