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

    // 전력 복구 후 배경
    public Sprite poweredBackground;

    // 조사 이벤트 목록
    public RoomInspectAction[] inspectActions;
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

[System.Serializable]
public class RoomInspectAction
{
    [Header("버튼 문구")]
    public string buttonText = "조사하기";

    [Header("조사 대사")]
    [TextArea(2, 4)]
    public string[] dialogues;

    [Header("획득 아이템")]
    public string rewardItem;

    [Header("조사 효과음")]
    public AudioClip sound;
}
