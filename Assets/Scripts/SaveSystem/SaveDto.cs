using System;
using System.Collections.Generic;

// 게임 저장 데이터
[Serializable]
public class SaveDto
{
    // 저장 파일 버전
    public int version = 1;

    // 플레이어 정보
    public int currentHP;
    public int currentSP;
    public int playerLevel;
    public int currentExp;
    public int expToNextLevel;

    // 저장한 장소
    public string roomID;

    // 인벤토리
    public List<string> items = new List<string>();

    // 숲 진행 기록
    public bool cabinClueFound;
    public bool crossroadClueEventCompleted;
    public bool foggyStoryCompleted;

    // 저택 진행 기록
    public bool houseClueFound;
    public bool mansionPowerRestored;
    public bool generatorDoorOpened;

    // 미궁 진행 기록
    public bool mazeBossDefeated;
    public bool mazeExitDoorOpened;


    // 숲 진행 상태
    public bool forestDoorOpened;
    public bool returnCharmGiven;
    public bool beyondDoorStoryCompleted;

    // 저택 조사 및 획득 상태
    public bool houseInspectCompleted;
    public bool mansionStudyVisited;
    public bool mansionBathroomVisited;
    public bool bathroomHealCollected;
    public bool spareFuseCollected;

    // 저택 기타 진행 상태
    public bool beyondDoorReturnAttempted;
    public bool mazeBossEventStarted;

    // 조사 완료 기록
    public List<string> completedInspectActions =
        new List<string>();

}
