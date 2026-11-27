using UnityEngine;

public class RoomBGMController : MonoBehaviour
{
    [SerializeField] private AudioManager audioManager;

    public void ApplyRoomBGM(RoomManager.RoomType room)
    {
        if (audioManager == null)
            return;

        switch (room)
        {
            // 저택
            case RoomManager.RoomType.BeyondDoor:
            case RoomManager.RoomType.MansionStudy:
            case RoomManager.RoomType.UpstairsLanding:
            case RoomManager.RoomType.MansionHallway:
            case RoomManager.RoomType.MansionBathroom:
            case RoomManager.RoomType.MansionBasementEntrance:
            case RoomManager.RoomType.MansionGeneratorRoom:
            case RoomManager.RoomType.MansionExitDoor:
                audioManager.PlayMansionBGM();
                break;

            // 미궁
            case RoomManager.RoomType.MazeEntrance:
            case RoomManager.RoomType.MazeExploration:
            case RoomManager.RoomType.MazeExit:
            case RoomManager.RoomType.MazeFairyEncounter:
                audioManager.PlayMazeBGM();
                break;

            // 보스 구역은 기존 전투 BGM 처리 유지
            case RoomManager.RoomType.MazeBossRoom:
                break;

            // 숲
            default:
                audioManager.PlayForestBGM();
                break;
        }
    }
}