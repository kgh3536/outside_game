using System.Collections.Generic;

// 진행 상태와 SaveDto 사이의 매핑을 담당하는 독립 서비스입니다.
// 기존 SaveDto 필드명과 파일 포맷은 그대로 유지합니다.
public static class RoomStateTransferService
{
    public sealed class Snapshot
    {
        public string roomID;
        public bool cabinClueFound;
        public bool crossroadClueEventCompleted;
        public bool foggyStoryCompleted;
        public bool forestDoorOpened;
        public bool returnCharmGiven;
        public bool beyondDoorStoryCompleted;
        public bool beyondDoorReturnAttempted;
        public bool houseClueFound;
        public bool mansionStudyVisited;
        public bool mansionBathroomVisited;
        public bool bathroomHealCollected;
        public bool spareFuseCollected;
        public bool generatorDoorOpened;
        public bool mansionPowerRestored;
        public bool mazeBossDefeated;
        public bool mazeBossEventStarted;
        public bool mazeExitDoorOpened;
        public HashSet<string> completedInspectActions = new HashSet<string>();
    }

    public static void Capture(SaveDto destination, Snapshot state)
    {
        if (destination == null || state == null) return;

        destination.roomID = state.roomID;
        destination.cabinClueFound = state.cabinClueFound;
        destination.crossroadClueEventCompleted = state.crossroadClueEventCompleted;
        destination.foggyStoryCompleted = state.foggyStoryCompleted;
        destination.forestDoorOpened = state.forestDoorOpened;
        destination.returnCharmGiven = state.returnCharmGiven;
        destination.beyondDoorStoryCompleted = state.beyondDoorStoryCompleted;
        destination.beyondDoorReturnAttempted = state.beyondDoorReturnAttempted;
        destination.houseClueFound = state.houseClueFound;
        destination.mansionStudyVisited = state.mansionStudyVisited;
        destination.mansionBathroomVisited = state.mansionBathroomVisited;
        destination.bathroomHealCollected = state.bathroomHealCollected;
        destination.spareFuseCollected = state.spareFuseCollected;
        destination.generatorDoorOpened = state.generatorDoorOpened;
        destination.mansionPowerRestored = state.mansionPowerRestored;
        destination.mazeBossDefeated = state.mazeBossDefeated;
        destination.mazeBossEventStarted = state.mazeBossEventStarted;
        destination.mazeExitDoorOpened = state.mazeExitDoorOpened;
        destination.completedInspectActions =
            RoomStateValidationService.CopyInspectActions(state.completedInspectActions);
    }

    public static Snapshot Read(SaveDto source)
    {
        if (source == null) return null;

        return new Snapshot
        {
            roomID = source.roomID,
            cabinClueFound = source.cabinClueFound,
            crossroadClueEventCompleted = source.crossroadClueEventCompleted,
            foggyStoryCompleted = source.foggyStoryCompleted,
            forestDoorOpened = source.forestDoorOpened,
            returnCharmGiven = source.returnCharmGiven,
            beyondDoorStoryCompleted = source.beyondDoorStoryCompleted,
            beyondDoorReturnAttempted = source.beyondDoorReturnAttempted,
            houseClueFound = source.houseClueFound,
            mansionStudyVisited = source.mansionStudyVisited,
            mansionBathroomVisited = source.mansionBathroomVisited,
            bathroomHealCollected = source.bathroomHealCollected,
            spareFuseCollected = source.spareFuseCollected,
            generatorDoorOpened = source.generatorDoorOpened,
            mansionPowerRestored = source.mansionPowerRestored,
            mazeBossDefeated = source.mazeBossDefeated,
            mazeBossEventStarted = source.mazeBossEventStarted,
            mazeExitDoorOpened = source.mazeExitDoorOpened,
            completedInspectActions =
                RoomStateValidationService.RestoreInspectActions(source.completedInspectActions)
        };
    }
}
