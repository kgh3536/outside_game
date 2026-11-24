using NUnit.Framework.Internal;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    // 배경 이미지
    public Image backgroundImage;
    // 상태 텍스트
    public TMP_Text dialogueText;

    [Header("장소별 캐릭터 및 대사 UI")]
    public GameObject yunaImage;

    // 숲과 미궁에서 사용할 기존 대사 색상
    private Color originalDialogueColor;

    // Dialogue System
    public DialogueManager dialogueManager;

    // Encounter System
    public EncounterManager encounterManager;

    // Player Status
    public PlayerStatus playerStatus;

    // Inventory System
    public InventoryManager inventoryManager;

    // Battle System
    public BattleManager battleManager;

    // 현재 장소 데이터
    public RoomData currentRoomData;

    // 모든 장소 데이터
    public RoomData[] allRooms;

    // 선택 버튼
    public GameObject leftButton;
    public GameObject frontButton;
    public GameObject rightButton;
    public GameObject backButton;

    // 기타 버튼
    public GameObject inspectButton;
    public GameObject doorButton;
    public GameObject studyInspectButton;

    // 저택 공통 조사 시스템
    public StudyInspectController studyInspectController;

    private bool forestDoorOpened = false;

    // 깊은 숲에 들어갈 때마다 부적을 무한히 지급하지 않도록 하기 위함임.
    private bool returnCharmGiven = false;

    // 깊은 숲에서 앞으로 이동한 횟수
    private int deepForestSteps = 0;

    // 단검 발견 확률 추가 보정
    [SerializeField, Range(0f, 1f)]
    private float daggerBonusChance = 0.08f;

    // 최대 8번 이동하면 단검 발견 보장
    [SerializeField]
    private int guaranteedDaggerStep = 8;

    // 대사 중복 방지
    private bool foggyStoryCompleted = false;

    // 오두막에서 단서를 찾았는가?
    public bool cabinClueFound = false;

    // 오두막 조사 대사 진행 중인지 확인
    private bool cabinInspectPlaying = false;

    [Header("조사 이미지")]
    public Image inspectImage;
    public TMP_Text inspectDescriptionText;

    public Sprite symbolSprite;

    // 칼림길의 단서 관련 대화를 완료했는가?
    public bool crossroadClueEventCompleted = false;

    // 단서를 얻었는가?
    private bool crossroadClueEventPlaying = false;

    // 공포 화면 효과
    public HorrorEffectController horrorEffect;

    // 장소별 UI 배치
    public RoomUILayoutController uiLayout;

    // 어두운 집 첫 방문 스토리 완료 여부
    private bool beyondDoorStoryCompleted = false;

    // 어두운 집 스토리 진행 중 여부
    private bool beyondDoorStoryPlaying = false;

    // 집 내부 조사
    public GameObject houseInspectButton;

    // 사진에서 단서를 발견했는지 확인
    private bool houseClueFound = false;

    // 사진 조사 대사가 진행 중인지 확인
    private bool houseInspectPlaying = false;

    // 집에서 뒤로가기를 시도했는지 확인
    private bool beyondDoorReturnAttempted = false;

    // 저택 2층 방문 기록
    private bool mansionStudyVisited = false;
    private bool mansionBathroomVisited = false;

    // 저택 아이템 획득 상태
    private bool bathroomHealCollected = false;
    private bool mansionItemInspectPlaying = false;

    // 화장실 회복 아이템
    [SerializeField]
    private string bathroomHealItemName = "회복 물약";

    private AudioSource inspectAudioSource;

    private HashSet<string> completedInspectActions =
        new HashSet<string>();

    private bool dataInspectPlaying = false;

    // 저택 퓨즈 조사
    private bool spareFuseCollected = false;
    private bool fuseInspectPlaying = false;

    // 발전기 시스템
    private bool mansionPowerRestored = false;
    private bool generatorRepairPlaying = false;

    // 저택 발전기실 문 개방 여부
    private bool generatorDoorOpened = false;

    [Header("발전기실 문 개방 후 복도 배경")]
    [SerializeField]
    private Sprite hallwayOpenedBackground;

    [Header("전력 복구 후 열린 발전기실 문")]
    [SerializeField]
    private Sprite hallwayBrightOpenedBackground;

    // 문을 여는 대사 중복 실행 방지
    private bool generatorDoorOpening = false;

    [Header("랜덤 미궁 배경")]
    public Sprite[] mazeBackgrounds = new Sprite[5];

    // 현재 미궁 배경 번호
    private int currentMazeIndex = -1;

    // 미궁에서 이동한 횟수
    private int mazeMoveCount = 0;

    // 미궁 휴식 공간
    [SerializeField]
    private Sprite mazeRestAreaBackground;

    [Range(0f, 1f)]
    [SerializeField]
    private float mazeRestChance = 0.15f;

    [SerializeField]
    private int mazeRestHealAmount = 25;

    // 현재 휴식 공간에 있는지 확인
    private bool mazeRestActive = false;

    // 마지막으로 휴식 공간이 등장한 미궁 이동 횟수
    private int lastMazeRestMoveCount = -1000;

    // 미궁 보물 상자
    [SerializeField]
    private Sprite mazeTreasureBackground;

    [Range(0f, 1f)]
    [SerializeField]
    private float mazeTreasureChance = 0.10f;

    [SerializeField] 
    private string mazeTreasureItemName = "회복 물약";

    // 현재 보물상자 공간에 있는지 확인
    private bool mazeTreasureActive = false;

    // 마지막으로 보물상자가 등장한 이동 횟수
    private int lastMazeTreasureMoveCount = -1000;

    // 상자를 열었는지 확인
    private bool mazeTreasureOpened = false;

    // 상자 개방 대사 진행 여부
    private bool mazeTreasureOpening = false;

    // 도박꾼이 이번 미궁에서 등장했는지 확인
    private bool mazeGamblerAppeared = false;

    // 도박꾼이 등장하기 시작하는 미궁 이동 횟수
    [SerializeField]
    private int mazeGamblerStartMove = 11;

    [Header("미궁 도박꾼 이미지")]
    public GameObject gamblerImage;
    public CanvasGroup gamblerCanvasGroup;

    [Header("미궁 도박꾼")]
    [Range(0f, 1f)]
    [SerializeField]
    private float mazeGamblerChance = 0.12f;

    // 윷 결과 공개 전에는 HP 및 아이템을 변경하지 않음
    private bool yutResultPending = false;

    // 미리 결정한 윷 결과
    private bool pendingYutIsMo = false;

    // 1: 첫 번째 승부, 2: 두 번째 승부
    private int pendingYutRound = 0;

    // 패배 시 적용할 예정 피해량
    private int pendingYutDamage = 0;

    [Header("도박꾼 윷놀이 연출")]
    [SerializeField] private GameObject yutResultImageObject;
    [SerializeField] private Image yutResultImage;

    [SerializeField] private Sprite yutMoSprite;
    [SerializeField] private Sprite yutDoSprite;

    [SerializeField] private AudioSource yutAudioSource;
    [SerializeField] private AudioClip yutThrowSound;


    [Header("도박꾼 퇴장 연출")]
    [SerializeField] private float gamblerFadeDuration = 0.5f;
    [SerializeField] private float gamblerShrinkScale = 0.9f;

    // 도박꾼 이벤트 진행 상태
    private enum MazeGamblerPhase
    {
        None,
        Talking,
        FirstChoice,
        SecondChoice,
        ReadyToLeave
    }

    private MazeGamblerPhase mazeGamblerPhase =
        MazeGamblerPhase.None;

    // "미궁 함정 설정"
    [Range(0f, 1f)]
    [SerializeField]
    private float mazeTrapDodgeChance = 0.3f;
     
    private bool mazeBossEventStarted = false;

    // 최종 보스 처치 여부
    private bool mazeBossDefeated = false;

    // 미궁 철문 개방
    [SerializeField]
    private Sprite mazeExitOpenedSprite;

    private bool mazeExitDoorOpened = false;
    private bool mazeExitDoorOpening = false;

    public bool IsMazeBossRoom()
    {
        return currentRoom == RoomType.MazeBossRoom;
    }

    // 미궁 진행 설정
    [SerializeField]
    private int mazeBossStartCount = 25;

    // 미궁 이벤트가 진행 중인지 확인
    private bool mazeEncounterActive = false;

    private bool fairyEndingStarted = false;

    // 기존 CanvasGroup 설정을 복구하기 위한 정보
    private struct DialogueButtonState
    {
        public float alpha;
        public bool interactable;
        public bool blocksRaycasts;
    }

    private readonly Dictionary<CanvasGroup, DialogueButtonState>
        dialogueButtonStates =
        new Dictionary<CanvasGroup, DialogueButtonState>();


    // 배경들
    public enum RoomType
    {
        ForestPath,
        ForestCrossroad,
        ForestLeft,
        DeepForest,
        FoggyForest,
        OldCabin,
        ForestDoor,
        CabinEntrance,
        // 문 너머의 새로운 장소
        BeyondDoor,

        // 저택 내부
        MansionStudy,
        MansionBasementEntrance,
        UpstairsLanding, // 저택 2층 계단참
        MansionHallway, // 저택 1층 복도
        MansionBathroom, // 저택 2층 화장실
        MansionGeneratorRoom, // 실제 발전기실
        MansionExitDoor, // 저택 출구
        MazeEntrance, // 미궁 입구
        MazeExploration,
        MazeBossRoom,
        MazeExit,

        MazeFairyEncounter
    }

    private RoomType currentRoom = RoomType.ForestPath;

#if UNITY_EDITOR

    public enum DebugCheckpoint
    {
        MansionLivingRoom,
        UpstairsLanding,
        MansionStudy,
        MansionBathroom,
        MansionHallway,

        // 미궁 체크포인트
        MazeEntrance,
        MazeExploration,
        MazeBossRoom,
        MazeExit
    }

    [Header("개발자 전용 체크 포인트")]
    [SerializeField]
    private DebugCheckpoint debugCheckpoint =
        DebugCheckpoint.MansionStudy;

#endif


    private void ApplyRoomBackground(RoomData roomData)
    {
        if (roomData == null)
        {
            Debug.LogWarning("RoomData가 연결되지 않았습니다.");
            return;
        }

        if (roomData.background == null)
        {
            Debug.LogWarning(
                roomData.roomID + "의 배경 이미지가 없습니다."
            );
            return;
        }

        // 기본 배경
        Sprite selectedBackground = roomData.background;

        // 전력 복구 후 기존 밝은 배경
        if (mansionPowerRestored &&
            roomData.poweredBackground != null)
        {
            selectedBackground = roomData.poweredBackground;
        }

        // 1층 복도에서 발전기실 문이 열린 상태라면
        if (currentRoom == RoomType.MansionHallway &&
            generatorDoorOpened)
        {
            if (mansionPowerRestored)
            {
                // 전력 복구 후 밝은 열린 문
                if (hallwayBrightOpenedBackground != null)
                    selectedBackground = hallwayBrightOpenedBackground;
            }
            else
            {
                // 전력 복구 전 어두운 열린 문
                if (hallwayOpenedBackground != null)
                    selectedBackground = hallwayOpenedBackground;
            }
        }

        backgroundImage.sprite = selectedBackground;
    }


    private RoomData GetTargetRoom(string choiceText)
    {
        if (currentRoomData == null || currentRoomData.choices == null)
        {
            return null;
        }

        foreach (RoomChoice choice in currentRoomData.choices)
        {
            if (choice == null)
            {
                continue;
            }

            if (choice.choiceText == choiceText)
            {
                return choice.targetRoom;
            }
        }

        return null;
    }

    private bool TryGetRoomType(RoomData roomData, out RoomType roomType)
    {
        roomType = default(RoomType);

        if (roomData == null)
        {
            return false;
        }

        // RoomData의 ID를 기존 RoomType으로 변환
        return System.Enum.TryParse(
            roomData.roomID,
            true,
            out roomType
        ) && System.Enum.IsDefined(typeof(RoomType), roomType);
    }

    private bool TryMoveByChoice(string choiceText)
    {
        // 현재 장소의 선택지에서 목적지 검색
        RoomData targetRoom = GetTargetRoom(choiceText);

        if (targetRoom == null)
        {
            Debug.LogWarning(
                "이동할 장소가 없습니다: " + choiceText
           );
            return false;
        }

        // RoomData의 ID를 RoomType으로 변환
        if (!TryGetRoomType(targetRoom, out RoomType targetType))
        {
            Debug.LogWarning(
                "RoomType 변환 실패: " + targetRoom.roomID
            );
            return false;
        }

        // 이동 전 장소 저장
        RoomType previousRoom = currentRoom;

        // 새로운 장소로 이동
        currentRoom = targetType;
        currentRoomData = targetRoom;

        // 배경, 대사 및 버튼 갱신
        ShowRoom();

        // 실제로 장소가 변경되었다면 인카운터 검사
        if (previousRoom != currentRoom &&
            currentRoom != RoomType.DeepForest)
        {
            CheckRoomEncounter();
        }

        return true;
    }

    private RoomData FindRoomData(RoomType roomType)
    {
        if (allRooms == null)
        {
            return null;
        }

        foreach (RoomData room in allRooms)
        {
            if (room == null)
            {
                continue;
            }

            if (System.Enum.TryParse(
                room.roomID,
                true,
                out RoomType parsedType)
            && System.Enum.IsDefined(typeof(RoomType), parsedType)
            && parsedType == roomType)
            {
                return room;
            }
        }

        return null;
    }

    private void ShowChoicesFromData()
    {
        if (currentRoomData == null)
        {
            Debug.LogWarning("현재 RoomData가 없습니다.");
            return;
        }

        // 일단 모든 방향 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        if (currentRoomData.choices == null)
        {
            return;
        }

        // RoomData에 등록된 선택지만 표시
        foreach (RoomChoice choice in currentRoomData.choices)
        {
            if (choice == null || choice.targetRoom == null)
            {
                continue;
            }

            switch (choice.choiceText)
            {
                case "왼쪽":
                    leftButton.SetActive(true);
                    break;

                case "앞으로":
                    frontButton.SetActive(true);
                    break;

                case "오른쪽":
                    rightButton.SetActive(true);
                    break;

                case "뒤로가기":
                    backButton.SetActive(true);
                    break;
            }
        }
    }

    // 기본 대사
    private void ShowDefaultDialogue()
    {
        if (currentRoomData == null)
        {
            Debug.LogWarning("현재 RoomData가 없습니다.");
            return;
        }

        // 발전기실에서 전력이 복구된 경우
        if (currentRoom == RoomType.MansionGeneratorRoom &&
            mansionPowerRestored)
        {
            dialogueText.text =
                "* 발전기가 일정한 소음을 내며 작동하고 있다.\n" +
                "* 천장의 조명이 밝게 켜져 있다.";

            return;
        }

        // 그 외에는 기존 RoomData의 기본 대사 출력
        dialogueText.text = currentRoomData.defaultDialogue;
    }

    private void OnEnable()
    {
        if (dialogueManager != null)
        {
            dialogueManager.OnDialogueStateChanged +=
                SetDialogueButtonsLocked;

            dialogueManager.OnLineShown += HandleYutDialogueLine;

            if (dialogueManager.IsDialogueActive)
                SetDialogueButtonsLocked(true);
        }
    }

    private void OnDisable()
    {
        if (dialogueManager != null)
        {
            dialogueManager.OnDialogueStateChanged -=
                SetDialogueButtonsLocked;

            dialogueManager.OnLineShown -= HandleYutDialogueLine;
        }

        SetDialogueButtonsLocked(false);
    }

    private bool HasRoomEvent(RoomEventType eventType)
    {
        if (currentRoomData == null)
        {
            return false;
        }

        return currentRoomData.roomEvent == eventType;
    }

    private void CheckRoomEncounter()
    {
        // 게임 오버 상태에서는 검사하지 않음
        if (battleManager.isGameOver)
        {
            return;
        }

        // DeepForest에서만 랜덤 인카운터 검사
        if (!HasRoomEvent(RoomEventType.RandomEncounter))
        {
            return;
        }

        EncounterManager.EncounterType encounter = encounterManager.CheckEncounter();

        if (encounter != EncounterManager.EncounterType.None)
        {
            leftButton.SetActive(false);
            frontButton.SetActive(false);
            rightButton.SetActive(false);
            backButton.SetActive(false);

            HandleEncounter(encounter);
        }
    }

    private bool TryGetNextInspect(
        out RoomInspectAction action,
        out string actionID)
    {
        action = null;
        actionID = null;

        if (currentRoomData == null ||
            currentRoomData.inspectActions == null)
            return false;

        for (int i = 0;
             i < currentRoomData.inspectActions.Length;
             i++)
        {
            string id = currentRoom.ToString() + "_" + i;

            if (completedInspectActions.Contains(id))
                continue;

            RoomInspectAction candidate =
                currentRoomData.inspectActions[i];

            if (candidate == null)
                continue;

            action = candidate;
            actionID = id;

            return true;
        }

        return false;
    }

    // 공통 조사 실행 함수
    private void InspectRoomDataEvent()
    {
        if (dataInspectPlaying)
            return;

        if (!TryGetNextInspect(
            out RoomInspectAction action,
            out string actionID))
            return;

        if (dialogueManager == null ||
            action.dialogues == null ||
            action.dialogues.Length == 0)
        {
            Debug.LogWarning("조사 대사가 설정되지 않았습니다.");
            return;
        }

        if (!string.IsNullOrEmpty(action.rewardItem) &&
            inventoryManager == null)
        {
            Debug.LogWarning("InventoryManager 연결이 없습니다.");
            return;
        }

        RoomType inspectedRoom = currentRoom;

        dataInspectPlaying = true;

        if (houseInspectButton != null)
            houseInspectButton.SetActive(false);

        // 효과음이 등록된 경우에만 재생
        if (inspectAudioSource != null &&
            action.sound != null)
        {
            inspectAudioSource.PlayOneShot(action.sound);
        }

        dialogueManager.StartDialogue(
            action.dialogues,
            () =>
            {
                // 조사 완료 기록
                completedInspectActions.Add(actionID);

                // 보상 아이템 지급
                if (!string.IsNullOrEmpty(action.rewardItem))
                {
                    inventoryManager.AddItem(
                        action.rewardItem
                    );
                }

                dataInspectPlaying = false;

                if (currentRoom == inspectedRoom)
                {
                    RefreshDataInspectButton();
                }
            }
        );
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // 게임 시작 시 대사 글씨 색상 저장
        if (dialogueText != null)
        {
            originalDialogueColor = dialogueText.color;
        }

        ShowRoom();
    }

    public void MoveForward()
    {
        // 발전기실 문 개방 대사 중 이동 차단
        if (generatorDoorOpening)
            return;

        // 도박꾼 이벤트 종료 후 탐험 재개 (먼저 실행)
        if (currentRoom == RoomType.MazeExploration &&
            mazeGamblerPhase != MazeGamblerPhase.None)
        {
            if (mazeGamblerPhase == MazeGamblerPhase.ReadyToLeave)
            {
                mazeGamblerPhase = MazeGamblerPhase.None;
                GenerateMazeRoom();
            }

            return;
        }

        // 저택
        if (currentRoom == RoomType.BeyondDoor)
        {
            // 저택 첫 방문 대사를 끝내기 전에는 이동 불가
            if (!beyondDoorStoryCompleted)
            {
                return;
            }

            // 거실 계단을 통해 2층으로 이동
            currentRoom = RoomType.UpstairsLanding;
            ShowRoom();
            return;
        }

        // 2층 계단참에서 정면 서재로 이동
        if (currentRoom == RoomType.UpstairsLanding)
        {
            currentRoom = RoomType.MansionStudy;
            ShowRoom();
            return;
        }

        
        if (currentRoom == RoomType.MansionBasementEntrance)
        {
            currentRoom = RoomType.MansionGeneratorRoom;
            ShowRoom();
            return;
        }

        // 저택 출구
        if (currentRoom == RoomType.MansionExitDoor)
        {
            // 발전기가 꺼져 있다면 탈출 불가
            if (!mansionPowerRestored)
            {
                dialogueManager.StartDialogue(
                    new string[]
                    {
                        "* 문이 열리지 않는다.",
                        "* 전자 잠금 장치에 전원이 들어오지 않는다.",
                        "유나: \"발전기를 작동시켜야겠어.\""
                    }
                );

                return;
            }

            // 발전기가 켜졌다면 미궁으로 이동
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 유나는 열린 출구를 향해 걸어갔다.",
                    "* 차가운 바람이 얼굴을 스친다.",
                    "유나: \"드디어 밖이야...\"",
                    "* 하지만 저택 밖에는 끝없이 이어지는 미궁이 있었다.",
                    "유나: \"...여긴 또 어디야?\""
                },
                () =>
                {
                    currentRoom = RoomType.MazeEntrance;
                    ShowRoom();
                }
            );

            return;
        }

        // 미궁 입구에서 첫 랜덤 공간으로 진입
        if (currentRoom == RoomType.MazeEntrance)
        {
            mazeMoveCount = 0;
            currentMazeIndex = -1;
            mazeGamblerAppeared = false;
            lastMazeRestMoveCount = -1000;
            GenerateMazeRoom();
            return;
        }

        // 휴식 공간에서 탐험 재개
        if (currentRoom == RoomType.MazeExploration &&
            mazeRestActive)
        {
            mazeRestActive = false;

            // 다음 랜덤 미궁 공간으로 이동
            GenerateMazeRoom();

            return;
        }

        // 보물상자 공간 처리
        if (currentRoom == RoomType.MazeExploration &&
            mazeTreasureActive)
        {
            // 상자를 여는 대사가 진행 중이라면 대기
            if (mazeTreasureOpening)
                return;

            // 아직 상자를 열지 않았다면
            if (!mazeTreasureOpened)
            {
                OpenMazeTreasure();
            }
            else
            {
                // 보물 획득 후 탐험 재개
                mazeTreasureActive = false;
                mazeTreasureOpened = false;

                GenerateMazeRoom();
            }

            return;
        }

        // 미궁에서 앞으로 이동
        if (currentRoom == RoomType.MazeExploration)
        {
            if (frontButton.activeSelf)
                GenerateMazeRoom();

            return;
        }

        if (currentRoom == RoomType.MazeExit)
        {
            // 철문 개방 대사 진행 중에는 이동 불가
            if (mazeExitDoorOpening)
                return;

            // 문이 아직 닫혀 있다면 열기
            if (!mazeExitDoorOpened)
            {
                OpenMazeExitDoor();
            }
            // 문이 열려 있다면 통과
            else
            {
                PassMazeExitDoor();
            }

            return;
        }

        // 요정 등장 장소에서 앞으로 이동
        if (currentRoom == RoomType.MazeFairyEncounter)
        {
            StartFairyEnding();
            return;
        }

        // 게임 오버 상태라면 정지
        if (battleManager.isGameOver)
        {
            return;
        }

        switch (currentRoom)
        {
            case RoomType.ForestPath:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.ForestCrossroad:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.DeepForest:

                ExploreDeepForest();
                return;

            case RoomType.ForestLeft:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.OldCabin:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.FoggyForest:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.ForestDoor:
                if (!forestDoorOpened)
                {
                    Debug.Log("문이 잠겨 있어 이동할 수 없다.");
                    return;
                }

                // RoomData를 이용해 문 너머로 이동
                TryMoveByChoice("앞으로");
                return;

            default:
                return;
        }
    }

    public void MoveBack()
    {
        // 오두막 조사 중에는 뒤로 이동할 수 없음
        if (currentRoom == RoomType.CabinEntrance &&
            cabinInspectPlaying)
        {
            return;
        }

        // 서재 또는 화장실일 떄
        if (currentRoom == RoomType.MansionStudy ||
            currentRoom == RoomType.MansionBathroom)
        {
            // 2층 계단 참으로 돌아가기
            currentRoom = RoomType.UpstairsLanding;
            ShowRoom();
            return;
        }

        if(currentRoom == RoomType.MansionStudy ||
            currentRoom == RoomType.MansionBasementEntrance)
        {
            TryMoveByChoice("뒤로가기");
            return;
        }

        // 2층이거나 1층 복도일 때
        if(currentRoom == RoomType.UpstairsLanding ||
            currentRoom == RoomType.MansionHallway)
        {
            // 1층 거실로 돌아가기.
            currentRoom = RoomType.BeyondDoor;
            ShowRoom();
            return;
        }

        // 발전기실 문 개방 대사 중 이동 차단
        if (generatorDoorOpening)
            return;

        // 지하 계단에서 1층 복도로 돌아가기
        if (currentRoom == RoomType.MansionBasementEntrance)
        {
            currentRoom = RoomType.MansionHallway;
            ShowRoom();
            return;
        }

        // 발전기실에서 지하 계단으로 이동
        if (currentRoom == RoomType.MansionGeneratorRoom)
        {
            currentRoom = RoomType.MansionHallway;
            ShowRoom();
            return;
        }

        // 저택 출구에서 복도로 이동
        if (currentRoom == RoomType.MansionExitDoor)
        {
            currentRoom = RoomType.MansionHallway;
            ShowRoom();
            return;
        }

        if (currentRoom == RoomType.MazeExit)
        {
            OpenMazeExitDoor();
            return;
        }

        // BeyondDoor에서는 숲으로 돌아갈 수 없음
        if (currentRoom == RoomType.BeyondDoor)
        {
            // 첫 방문 스토리가 진행 중이면 실행하지 않음
            if (!beyondDoorStoryCompleted ||
                beyondDoorStoryPlaying)
            {
                return;
            }

            // 이미 뒤로가기를 시도했거나 사진 조사 중이면 실행하지 않음
            if (beyondDoorReturnAttempted ||
                houseInspectPlaying)
            {
                return;
            }

            // 뒤로가기를 시도한 상태 저장
            beyondDoorReturnAttempted = true;

            // 뒤로가기 대사 중 사진 조사 버튼 숨김
            if(houseInspectButton != null)
            {
                houseInspectButton.SetActive(false);
            }

            // 서재와 화장실에서 뒤로가기
            if (currentRoom == RoomType.MansionStudy ||
                currentRoom == RoomType.MansionBathroom)
            {
                currentRoom = RoomType.UpstairsLanding;
                ShowRoom();
                return;
            }

            string[] livingRoomDialogues =
                    {
                        "* 유나는 다시 돌아갈려고 했다.",
                        "* 하지만 어찌된 일인지 문이 열리지 않는다.",
                        "유나: 잠긴건가...?",
                        "* 문 손잡이에 힘을 주었지만 소용없었다.",
                        "유나: ...아무래도 다른 출구를 찾아봐야 할 것 같아."
                    };

            dialogueManager.StartDialogue(
                livingRoomDialogues,
                () =>
                {
                    backButton.SetActive(false);

                    // 사진 조사 전이라면 조사 버튼 다시 표시
                    if(currentRoom == RoomType.BeyondDoor &&
                    houseInspectButton != null &&
                    beyondDoorStoryCompleted && !houseClueFound)
                    {
                        houseInspectButton.SetActive(true);
                    }
                }
            );

            // 실제 장소 이동 방지
            return;
        }

        // 미궁에서는 뒤로갈 수 없음
        if (currentRoom == RoomType.MazeEntrance ||
            currentRoom == RoomType.MazeExploration ||
            currentRoom == RoomType.MazeBossRoom)
        {
            return;
        }

        // 게임 오버 상태라면 정지
        if (battleManager.isGameOver)
        {
            return;
        }

        switch (currentRoom)
        {
            case RoomType.ForestLeft:
            case RoomType.FoggyForest:
            case RoomType.OldCabin:
            case RoomType.ForestDoor:
            case RoomType.CabinEntrance:
            case RoomType.BeyondDoor:
                TryMoveByChoice("뒤로가기");
                return;

            case RoomType.DeepForest:
                if(inventoryManager.RemoveItem("귀환의 부적"))
                {
                    // 귀환 부적 사용 : 갈림길로 즉시 이동
                    currentRoom = RoomType.ForestCrossroad;
                }
                else
                {
                    // 부적이 없을 경우 일반 경로로 복귀
                    currentRoom = RoomType.FoggyForest;
                }
                ShowRoom();
                return;

            default:
                return;
        }
    }

    public void MoveLeft()
    {
        // 발전기실 문 개방 대사 중 이동 차단
        if (generatorDoorOpening)
            return;

        // 도박꾼 선택지: 승부 수락
        if (currentRoom == RoomType.MazeExploration &&
            mazeGamblerPhase != MazeGamblerPhase.None)
        {
            if (mazeGamblerPhase == MazeGamblerPhase.FirstChoice)
                PlayMazeGamblerFirst();
            else if (mazeGamblerPhase == MazeGamblerPhase.SecondChoice)
                PlayMazeGamblerSecond();

            return;
        }

        if (currentRoom == RoomType.MansionHallway)
        {
            currentRoom = RoomType.MansionExitDoor;
            ShowRoom();
            return;
        }

        // 저택 거실에서 왼쪽을 누르면 서재로 이동
        if (currentRoom == RoomType.BeyondDoor)
        {
            TryMoveByChoice("왼쪽");
            return;
        }

        
        if (currentRoom == RoomType.MazeExploration)
        {
            if (leftButton.activeSelf)
                GenerateMazeRoom();

            return;
        }

        // 게임 오버 상태라면 정지
        if (battleManager.isGameOver)
        {
            return;
        }

        if (currentRoom != RoomType.ForestCrossroad)
        {
            return;
        }

        // 이름 변경: 저택 출구에서만 "저택 출구"로 변경
        if (currentRoom == RoomType.MansionHallway)
        {
            currentRoom = RoomType.MansionExitDoor;
            ShowRoom();
            return;
        }


        TryMoveByChoice("왼쪽");
    }

    public void MoveRight()
    {
        // 발전기실 문 개방 대사 중 이동 차단
        if (generatorDoorOpening)
            return;

        // 도박꾼 선택지: 거절
        if (currentRoom == RoomType.MazeExploration &&
            mazeGamblerPhase != MazeGamblerPhase.None)
        {
            if (mazeGamblerPhase == MazeGamblerPhase.FirstChoice)
                DeclineMazeGambler();
            else if (mazeGamblerPhase == MazeGamblerPhase.SecondChoice)
                StartMazeGamblerFarewell();

            return;
        }

        if (currentRoom == RoomType.MansionHallway)
        {
            // 이미 문을 열었다면
            if (generatorDoorOpened)
            {
                currentRoom = RoomType.MansionGeneratorRoom;
                ShowRoom();
                return;
            }

            // 문을 여는 대사 진행 중이라면 중복 실행 방지
            if (generatorDoorOpening)
            {
                return;
            }

            // 발전기실 열쇠가 없는 경우
            if (!inventoryManager.HasItem("발전기실 열쇠"))
            {
                dialogueManager.StartDialogue(
                    new string[]
                    {
                        "* 문이 굳게 잠겨 있다.",
                        "유나: \"열쇠가 필요할 것 같아.\""
                    }
                );

                return;
            }

            // 열쇠가 있을 때만 최초 1회만 실행
            generatorDoorOpening = true;

            // 문 개방 대사가 끝날 때까지 이동 버튼 숨기기
            leftButton.SetActive(false);
            frontButton.SetActive(false);
            rightButton.SetActive(false);
            backButton.SetActive(false);

            // 조사 버튼도 숨기기
            if (houseInspectButton != null)
                houseInspectButton.SetActive(false);

            if (inspectButton != null)
                inspectButton.SetActive(false);

            if (doorButton != null)
                doorButton.SetActive(false);

            // 열쇠가 있는 경우
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 유나는 발전기실 열쇠를 꺼냈다.",
                    "* 철컥!",
                    "* 잠겨 있던 문이 열렸다.",
                    "유나: \"아래로 내려가는 계단이 있네...\""
                },
                () =>
                {
                    generatorDoorOpening = false;
                    generatorDoorOpened = true;

                    // 열쇠는 최초 개방 시 한 번만 사용
                    inventoryManager.RemoveItem("발전기실 열쇠");

                    // 지하로 자동 이동하지 않고 1층 복도 유지
                    currentRoom = RoomType.MansionHallway;

                    // 열린 문 배경과 이동 버튼 갱신
                    ShowRoom();

                    dialogueText.text =
                        "* 발전기실 문이 열린 채로 남아 있다.";
                }
            );

            return;
        }

        if (currentRoom == RoomType.BeyondDoor)
        {
            // 저택 첫 방문 대사를 끝내기 전에는 이동 불가
            if (!beyondDoorStoryCompleted)
            {
                Debug.Log("저택 첫 방문 대사 진행 중");
                return;
            }

            // 거실에서 오른쪽 복도로 이동
            currentRoom = RoomType.MansionHallway;
            ShowRoom();
            return;
        }

        // 2층 계단참에서 오른쪽 화장실로 이동
        if (currentRoom == RoomType.UpstairsLanding)
        {
            currentRoom = RoomType.MansionBathroom;
            ShowRoom();
            return;
        }

        // 저택 거실에서 오른쪽을 누르면 지하 발전기실 입구로 이동
        if (currentRoom == RoomType.BeyondDoor)
        {
            TryMoveByChoice("오른쪽");
            return;
        }

        // 미궁에서 오른쪽으로 이동
        if (currentRoom == RoomType.MazeExploration)
        {
            // 오른쪽 길이 있는 미궁 배경만 이동 허용
            if (currentMazeIndex == 0 ||
                currentMazeIndex == 2 ||
                currentMazeIndex == 4)
            {
                GenerateMazeRoom();
            }
            else
            {
                Debug.LogWarning("현재 미궁에는 오른쪽 길이 없습니다.");
            }

            return;
        }

        // 게임 오버 상태라면 정지
        if (battleManager.isGameOver)
        {
            return;
        }

        // 갈림길이 아니라면 이동 불가
        if (currentRoom != RoomType.ForestCrossroad)
        {
            return;
        }

        TryMoveByChoice("오른쪽");
    }

    // 탐험 버튼 복구
    public void RestoreExplorationButtons()
    {
        // 미궁 전투가 끝났을 때
        if (currentRoom == RoomType.MazeExploration)
        {
            FinishMazeEncounter();
            return;
        }

        // 깊은 숲에서 전투가 끝났을 때
        if (currentRoom == RoomType.DeepForest)
        {
            backButton.SetActive(false);
            backButton.SetActive(true);
        }
    }

    private void SetDialogueButtonsLocked(bool locked)
    {
        if (!locked)
        {
            // 대사가 끝나면 원래 CanvasGroup 설정 복구
            foreach (var entry in dialogueButtonStates)
            {
                if (entry.Key == null)
                    continue;

                entry.Key.alpha = entry.Value.alpha;
                entry.Key.interactable = entry.Value.interactable;
                entry.Key.blocksRaycasts = entry.Value.blocksRaycasts;
            }

            dialogueButtonStates.Clear();
            return;
        }

        // 대사 중 숨길 탐험 버튼
        GameObject[] buttons =
        {
        leftButton,
        frontButton,
        rightButton,
        backButton,
        inspectButton,
        doorButton,
        houseInspectButton,
        studyInspectButton
    };

        foreach (GameObject button in buttons)
        {
            if (button == null)
                continue;

            // 기존 CanvasGroup이 있으면 재사용
            CanvasGroup group = button.GetComponent<CanvasGroup>();

            if (group == null)
                group = button.AddComponent<CanvasGroup>();

            // 같은 버튼이 중복 지정돼도 원래 값은 한 번만 저장
            if (!dialogueButtonStates.ContainsKey(group))
            {
                dialogueButtonStates.Add(group, new DialogueButtonState
                {
                    alpha = group.alpha,
                    interactable = group.interactable,
                    blocksRaycasts = group.blocksRaycasts
                });
            }

            // 대사 중 버튼 숨김 및 조작 차단
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
    }

    private void ShowRoom()
    {
        // 현재 RoomType에 맞는 RoomData 검색
        RoomData foundData = FindRoomData(currentRoom);

        // 서재와 화장실 방문 여부 기록
        if (currentRoom == RoomType.MansionStudy)
        {
            mansionStudyVisited = true;
        }
        else if (currentRoom == RoomType.MansionBathroom)
        {
            mansionBathroomVisited = true;
        }

        if (foundData != null)
        {
            currentRoomData = foundData;
            ApplyRoomBackground(currentRoomData);
        }
        else
        {
            Debug.LogWarning(
                "현재 장소의 RoomData를 찾지 못했습니다: " + currentRoom
            );

            return;
        }

        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        doorButton.SetActive(false);
        backButton.SetActive(false);

        // 사진 조사 버튼 초기화
        if(houseInspectButton != null)
        {
            houseInspectButton.SetActive(false);
        }

        // 현재 장소가 저택인가?
        bool isMansion =
            currentRoom == RoomType.BeyondDoor ||
            currentRoom == RoomType.MansionStudy ||
            currentRoom == RoomType.MansionBasementEntrance ||
            currentRoom == RoomType.UpstairsLanding ||
            currentRoom == RoomType.MansionHallway ||
            currentRoom == RoomType.MansionBathroom ||
            currentRoom == RoomType.MansionGeneratorRoom ||
            currentRoom == RoomType.MansionExitDoor;

        if (yunaImage != null)
        {
            yunaImage.SetActive(!isMansion);

            Debug.Log(
                "현재 장소: " + currentRoom +
                " / 저택 여부: " + isMansion +
                " / 유나 이미지 활성화: " + yunaImage.activeSelf
            );
        }
        else
        {
            Debug.LogWarning("Yuna Image가 Inspector에 연결되지 않았습니다.");
        }

        // 저택에서는 대사를 흰색으로 표시
        if (dialogueText != null)
        {
            dialogueText.color = isMansion
                ? Color.white
                : originalDialogueColor;
        }

        if (uiLayout != null)
        {
            uiLayout.ApplyLayout(isMansion);

            uiLayout.ResetBackButtonLabel();

            if (currentRoom == RoomType.BeyondDoor)
            {
                uiLayout.ApplyLivingRoomLayout();
            }
            else if (currentRoom == RoomType.MansionStudy)
            {
                uiLayout.ApplyStudyLayout();
            }
            else if (currentRoom == RoomType.MansionBathroom)
            {
                uiLayout.ApplyBathroomLayout();
            }
            else if (currentRoom == RoomType.MansionHallway)
            {
                uiLayout.ApplyHallwayLayout();
            }
            else if (currentRoom == RoomType.UpstairsLanding)
            {
                uiLayout.ApplyUpstairsLandingLayout();
            }
        }

        switch (currentRoom)
        {
            case RoomType.ForestPath:

                // 대사 출력
                ShowDefaultDialogue();
                // 선택지 보여주기
                ShowChoicesFromData();

                backButton.SetActive(false);
                break;


            case RoomType.ForestCrossroad:

                // 기존 RoomData의 이동 선택지 표시
                ShowChoicesFromData();

                if (forestDoorOpened)
                {
                    dialogueText.text =
                        "* 다시 갈림길에 도착했다.\n" +
                        "* 왼쪽 문은 이미 열려있다.";
                }
                else if (foggyStoryCompleted)
                {
                    dialogueText.text =
                        "* 익숙한 갈림길이다.\n" +
                        "* 아직 확인하지 못한 길이 남아 있다.";
                }
                else
                {
                    ShowDefaultDialogue();
                }

                break;


            case RoomType.ForestLeft:

                ShowDefaultDialogue();
                ShowChoicesFromData();
                break;

            case RoomType.DeepForest:

                ShowDefaultDialogue();

                // 최초 방문 시 귀환의 부적 지급
                if (!returnCharmGiven)
                {
                    inventoryManager.AddItem("귀환의 부적");
                    returnCharmGiven = true;
                }

                // 단검을 찾기 전에는 앞으로만 탐험
                leftButton.SetActive(false);
                rightButton.SetActive(false);
                backButton.SetActive(false);

                frontButton.SetActive(true);

                break;

            case RoomType.OldCabin:
                ShowDefaultDialogue();
                ShowChoicesFromData();
                break;

            case RoomType.FoggyForest:
                // 스토리가 시작되기 전에는 이동 버튼 숨기기
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);
                backButton.SetActive(false);

                if (HasRoomEvent(RoomEventType.FoggyStory) && !foggyStoryCompleted)
                {
                    // 첫 방문 시 공포 화면 효과 실행
                    if (horrorEffect != null)
                    {
                        horrorEffect.PlayFoggyEffect();
                    }

                    string[] foggyDialogues =
                    {
                        "* 안개가 점점 짙어지고 있다.",
                        "유나: 이상해... 아까부터 같은 곳을 걷고 있는 것 같아...",
                        "유나: 분명 앞으로 걸어왔는데...",
                        "* [터벅] [터벅]...",
                        "* 뒤쪽에서 희미한 발소리가 들린다.",
                        "유나: ... 누구 있어?"
                    };

                    dialogueManager.StartDialogue(
                        foggyDialogues,
                        () =>
                        {
                            // 첫 방문 스토리 완료
                            foggyStoryCompleted = true;

                            // 대사가 끝났을 때 선택지 표시
                            ShowChoicesFromData();
                        }
                    );
                }
                else
                {
                    // 일반 대사는 RoomData에서 불러오기
                    ShowDefaultDialogue();

                    // RoomData에 등록된 이동 버튼 표시
                    ShowChoicesFromData();
                }
                break;

            case RoomType.ForestDoor:

                // 문 개방 여부에 따른 대사
                if (forestDoorOpened)
                {
                    dialogueText.text = "* 문은 이미 열려 있다.";
                }
                else
                {
                    ShowDefaultDialogue();
                }

                // 일반 이동 선택지
                ShowChoicesFromData();

                // 문이 열렸고 앞으로 이동할 장소가 연결된 경우에만 표시
                frontButton.SetActive(
                    forestDoorOpened &&
                    GetTargetRoom("앞으로") != null
                );

                // 해당 장소에 ForestDoor 이벤트가 있고, 아직 문을 열지 않았을 때만 조사 버튼 표시
                doorButton.SetActive(
                    HasRoomEvent(RoomEventType.ForestDoor)
                    && !forestDoorOpened
                );

                break;

            case RoomType.CabinEntrance:
                ShowDefaultDialogue();
                ShowChoicesFromData();
                break;

            case RoomType.BeyondDoor:
                // RoomData에 따른 방향 버튼 표시
                ShowChoicesFromData();

                // 집에 들어온 뒤에는 숲으로 돌아갈 수 없음
                backButton.SetActive(false);

                // 첫 방문 스토리 이벤트
                if (HasRoomEvent(RoomEventType.BeyondDoorStory)
                    && !beyondDoorStoryCompleted
                    && !beyondDoorStoryPlaying)
                {
                    beyondDoorStoryPlaying = true;

                    // 스토리 진행 중에는 이동 버튼 숨김
                    leftButton.SetActive(false);
                    frontButton.SetActive(false);
                    rightButton.SetActive(false);
                    backButton.SetActive(false);

                    string[] beyondDoorDialogue =
                    {
                        "* 어둠에 잠긴 집 안은 이상할 정도로 고요하다.",

                        "유나: 왜 문 안에 집이 있는 거지...?",

                        "* 집 안에는 낡은 소파와 오래된 가구들이 희미하게 보인다.",

                        "유나: 이상해... 문 안에 이런 공간이 있다고?",

                        "* 집 안은 고요하다.",

                        "유나: 저기요? 누구 계신가요?",

                        "* ...",

                        "* ...대답은 돌아오지 않았다.",
                    };

                    dialogueManager.StartDialogue(
                        beyondDoorDialogue,
                        () =>
                        {
                            // 첫 방문 스토리 완료
                            beyondDoorStoryCompleted = true;
                            beyondDoorStoryPlaying = false;

                            if (currentRoom == RoomType.BeyondDoor)
                            {
                                leftButton.SetActive(false);
                                frontButton.SetActive(false);
                                rightButton.SetActive(false);
                                backButton.SetActive(false);

                                // 이후 탐색을 위한 버튼 갱신
                                ShowChoicesFromData();

                                // 뒤로가기 시도를 하지 않았다면 버튼 표시
                                backButton.SetActive(!beyondDoorReturnAttempted);

                                // 사진 조사 버튼 표시
                                if (houseInspectButton != null)
                                {
                                    houseInspectButton.SetActive(
                                        !houseClueFound
                                    );

                                    RefreshMansionInspectButton();
                                }
                                else
                                {
                                    Debug.LogError(
                                        "HouseInspectButton 연결이 없습니다."
                                    );
                                }
                            }
                        }
                    );
                }

                else if (!beyondDoorStoryPlaying)
                {
                    ShowDefaultDialogue();

                    // 뒤로가기를 시도하지 않았다면 표시
                    backButton.SetActive(!beyondDoorReturnAttempted);

                    // 사진을 조사하지 않았다면 표시
                    if (houseInspectButton != null)
                    {
                        houseInspectButton.SetActive(
                            beyondDoorStoryCompleted &&
                            !houseClueFound &&
                            !houseInspectPlaying
                        );
                    }
                }

                // 첫 방문 스토리가 끝나고, 사진을 아직 조사하지 않은 경우에만 버튼 표시
                if (houseInspectButton != null)
                {
                    houseInspectButton.SetActive(
                        beyondDoorStoryCompleted &&
                        !houseClueFound &&
                        !houseInspectPlaying
                    );
                }
                break;
            

            case RoomType.UpstairsLanding:
                ShowDefaultDialogue(); 
                ShowChoicesFromData(); 
                break;


            case RoomType.MansionHallway:
                {
                    ShowDefaultDialogue();
                    ShowChoicesFromData();

                    // 발전기실 문은 열린 후에도 계속 표시
                    rightButton.SetActive(true);

                    TMP_Text rightText =
                        rightButton.GetComponentInChildren<TMP_Text>(true);

                    if (rightText != null)
                    {
                        rightText.text = generatorDoorOpened
                            ? "열린 발전기실 문"
                            : "발전기실 문";
                    }

                    // 문 개방 여부와 상관없이 저택 출구 표시
                    leftButton.SetActive(true);

                    TMP_Text exitText =
                        leftButton.GetComponentInChildren<TMP_Text>(true);

                    if (exitText != null)
                    {
                        exitText.text = "저택 출구";
                    }

                    break;
                }


            case RoomType.MansionBathroom:
                ShowDefaultDialogue();
                ShowChoicesFromData();
                break;

            case RoomType.MansionBasementEntrance:
                // 지하 발전기실 입구 대사 표시
                ShowDefaultDialogue();

                // RoomData의 뒤로가기 버튼 표시
                ShowChoicesFromData();

                frontButton.SetActive(true);

                TMP_Text frontText =
                    frontButton.GetComponentInChildren<TMP_Text>(true);

                if (frontText != null)
                {
                    frontText.text = "발전기실 입장";
                }

                break;

            case RoomType.MansionGeneratorRoom:
                {
                    ShowDefaultDialogue();
                    ShowChoicesFromData();
                    break;
                }

            case RoomType.MansionExitDoor:
                {
                    ShowDefaultDialogue();
                    ShowChoicesFromData();

                    // 전력 복구 여부에 따라 대사 변경
                    if (mansionPowerRestored)
                    {
                        dialogueManager.StartDialogue(
                            new string[]
                            {
                                "* 전원이 복구되면서 출구 문이 열렸다.",
                                "유나: \"드디어 나갈 수 있겠어.\""
                            },
                            () =>
                            {
                                if (currentRoom == RoomType.MansionExitDoor)
                                    backButton.SetActive(true);
                            }
                        );
                    }
                    else
                    {
                        dialogueManager.StartDialogue(
                            new string[]
                            {
                                "* 출구 문은 굳게 닫혀 있다.",
                                "유나: \"열리지 않아.\"",
                                "* 옆에는 전자 잠금 장치가 있었다.",
                                "유나: \"아무래도 전기를 복구해야 할 것 같아.\""
                            },
                            () =>
                            {
                                if (currentRoom == RoomType.MansionExitDoor)
                                    backButton.SetActive(true);
                            }
                        );
                    }

                    frontButton.SetActive(true);

                    TMP_Text doorText = frontButton.GetComponentInChildren<TMP_Text>(true);

                    if (doorText != null)
                    {
                        doorText.text = mansionPowerRestored
                            ? "저택 나가기"
                            : "문 확인하기";
                    }
                    break;
                }

            case RoomType.MazeEntrance:
                {
                    ShowDefaultDialogue();
                    ShowChoicesFromData();

                    frontButton.SetActive(true);
                    backButton.SetActive(false);

                    TMP_Text entranceText =
                        frontButton.GetComponentInChildren<TMP_Text>(true);

                    if(entranceText != null)
                    {
                        entranceText.text = "미궁 진입";
                    }
                    break;
                }

            case RoomType.MazeExploration:
                ShowMazeRoom();
                break;

            case RoomType.MazeBossRoom:
                ShowDefaultDialogue();
                ShowChoicesFromData();

                // 보스 구역에서는 일반 탐험 버튼 숨기기
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);
                backButton.SetActive(false);

                break;

            case RoomType.MazeExit:
                ShowDefaultDialogue();
                ShowChoicesFromData();

                leftButton.SetActive(false);
                rightButton.SetActive(false);
                backButton.SetActive(false);

                // 문을 여는 대사가 진행 중일 때만 버튼 숨기기
                frontButton.SetActive(!mazeExitDoorOpening);

                // 철문의 개방 상태에 따라 버튼 이름 변경
                SetMazeButtonLabel(
                    frontButton,
                    mazeExitDoorOpened ? "문 통과" : "철문 열기"
                );

                // 문이 열린 상태라면 열린 배경 표시
                if (mazeExitDoorOpened &&
                    mazeExitOpenedSprite != null)
                {
                    backgroundImage.sprite = mazeExitOpenedSprite;
                }

                break;

            case RoomType.MazeFairyEncounter:
                {
                    ShowDefaultDialogue();
                    ShowChoicesFromData();

                    leftButton.SetActive(false);
                    frontButton.SetActive(false);
                    rightButton.SetActive(false);
                    backButton.SetActive(false);

                    break;
                }

        }

        // 오두막 내부에서 조사 중이 아닐 때만 버튼 표시
        if (inspectButton != null)
        {
            inspectButton.SetActive(
                currentRoom == RoomType.CabinEntrance &&
                HasRoomEvent(RoomEventType.CabinClue) &&
                !cabinInspectPlaying
            );
        }

        // 2층 계단참과 1층 복도에서 뒤로가기 버튼 표시
        if (currentRoom == RoomType.UpstairsLanding ||
            currentRoom == RoomType.MansionHallway ||
            currentRoom == RoomType.MansionStudy ||
            currentRoom == RoomType.MansionBathroom ||
            currentRoom == RoomType.MansionBasementEntrance ||
            currentRoom == RoomType.MansionGeneratorRoom)
        {
            if (backButton != null)
            {
                backButton.SetActive(true);
            }
        }

        // 2층 계단참에서 방문 기록에 맞춰 버튼 문구 갱신
        // (기존 UI 배치 처리와 ShowChoicesFromData() 실행이 끝난 다음에 처리)
        if (uiLayout != null)
        {
            // 2층 계단참에서는 방문 기록 표시
            if(currentRoom == RoomType.UpstairsLanding)
            {
                uiLayout.UpdateUpstairsLandingLabels(
                    mansionStudyVisited,
                    mansionBathroomVisited
                );
            }

            // 1층 거실로 돌아오면 문구 초기화
            else if (currentRoom == RoomType.BeyondDoor)
            {
                uiLayout.UpdateLivingRoomFrontLabel();
            }
        }

        // 기존 서재 전용 버튼은 사용하지 않음
        // 조사 기능은 공통 버튼으로 실행
        if (studyInspectButton != null)
        {
            studyInspectButton.SetActive(false);
        }
        // 공통 조사 버튼 갱신
        RefreshMansionInspectButton();
    }

    private void ExploreDeepForest()
    {
        if (battleManager.isBattleActive ||
            battleManager.isGameOver)
            return;

        // 단검을 이미 가지고 있다면 복귀
        if (inventoryManager.HasItem("낡은 단검"))
        {
            currentRoom = RoomType.ForestCrossroad;
            ShowRoom();
            return;
        }

        // 탐험 횟수 증가
        deepForestSteps++;

        // 기존 인카운터 확률 사용
        EncounterManager.EncounterType encounter =
            encounterManager.CheckEncounter();

        // 최대 이동 횟수에 도달하면 단검 확정
        if (deepForestSteps >= guaranteedDaggerStep)
        {
            encounter = EncounterManager.EncounterType.Item;
        }
        // 단검이 나오지 않았다면 추가 발견 기회
        else if (encounter != EncounterManager.EncounterType.Item &&
                 Random.value < daggerBonusChance)
        {
            encounter = EncounterManager.EncounterType.Item;
        }

        if (encounter == EncounterManager.EncounterType.None)
        {
            dialogueText.text =
                "* 유나는 숲속을 조금 더 걸어갔다.\n" +
                "유나: \"아직 아무것도 발견하지 못했어...\"";

            return;
        }

        // 인카운터 중 이동 버튼 숨기기
        frontButton.SetActive(false);
        backButton.SetActive(false);

        HandleEncounter(encounter);
    }

    private void GenerateMazeRoom()
    {
        if (gamblerImage != null)
        {
            gamblerImage.SetActive(false);
        }

        // 게임 오버 상태라면 이동하지 않음
        if (battleManager != null && battleManager.isGameOver)
            return;

        int nextIndex = Random.Range(0, 5);

        // 바로 이전과 동일한 배경이 연속으로 나오지 않도록 처리
        if (nextIndex == currentMazeIndex)
        {
            nextIndex = (nextIndex + Random.Range(1, 5)) % 5;
        }

        currentMazeIndex = nextIndex;
        mazeMoveCount++;

        // 쵲종 보스 구역에 도달했늕지 확인
        if(mazeMoveCount >= mazeBossStartCount)
        {
            currentRoom = RoomType.MazeBossRoom;

            // 보스 방 배경 표시
            ShowRoom();

            // 보스 등장 대사 및 전투 시작
            StartMazeBossEncounter();

            return;
        }

        currentRoom = RoomType.MazeExploration;

        Debug.Log("미궁 이동 횟수: " + mazeMoveCount);
        Debug.Log("선택된 미궁 배경: " + currentMazeIndex);

        ShowRoom();

        // 보스 구역에 가까워졌다는 메시지
        if (mazeMoveCount == mazeBossStartCount - 3)
        {
            // 대사 진행 중 방향 버튼 숨기기
            leftButton.SetActive(false);
            frontButton.SetActive(false);
            rightButton.SetActive(false);

            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 미궁을 한참 걷던 중, 멀리서 희미한 빛이 보였다.",
                    "유나: 저 빛은 뭐지...?",
                    "* 차가운 바람이 미궁 깊은 곳에서 불어왔다.",
                    "유나: 혹시... 출구가 가까워진 걸까?"
                },
                () =>
                {
                    // 대사가 끝나면 원래 미궁 버튼 복구
                    if (currentRoom == RoomType.MazeExploration)
                    {
                        ShowMazeRoom();
                    }
                }
            );

            return;
        }

        // 휴식 공간이 등장했다면 일반 인카운터는 실행하지 않음
        if (TryStartMazeRestArea())
        {
            return;
        }

        // 보물상자 공간 검사
        if (TryStartMazeTreasureArea())
        {
            return;
        }

        // 도박꾼 NPC 이벤트
        if (TryStartMazeGambler())
        {
            return;
        }

        // 기존 랜덤 인카운터
        CheckMazeEncounter();
    }

    private void ShowMazeRoom()
    {
        // 일반 이동 버튼 초기화
        ShowChoicesFromData();

        // 등록된 랜덤 미궁 배경 적용
        if (mazeBackgrounds != null &&
            currentMazeIndex >= 0 &&
            currentMazeIndex < mazeBackgrounds.Length &&
            mazeBackgrounds[currentMazeIndex] != null)
        {
            backgroundImage.sprite =
                mazeBackgrounds[currentMazeIndex];
        }
        else
        {
            Debug.LogWarning("미궁 배경 이미지가 연결되지 않았습니다.");
        }

        // 배경 종류에 맞게 이동 방향 결정
        bool canLeft =
            currentMazeIndex == 0 ||
            currentMazeIndex == 1 ||
            currentMazeIndex == 3 ||
            currentMazeIndex == 4;

        bool canFront =
            currentMazeIndex == 0 ||
            currentMazeIndex == 1 ||
            currentMazeIndex == 2 ||
            currentMazeIndex == 3;

        bool canRight =
            currentMazeIndex == 0 ||
            currentMazeIndex == 2 ||
            currentMazeIndex == 4;


        leftButton.SetActive(canLeft);
        frontButton.SetActive(canFront);
        rightButton.SetActive(canRight);

        // 미궁에서는 돌아갈 수 없음
        backButton.SetActive(false);

        // 저택에서 변경되었던 버튼 문구 초기화
        SetMazeButtonLabel(leftButton, "왼쪽");
        SetMazeButtonLabel(frontButton, "앞으로");
        SetMazeButtonLabel(rightButton, "오른쪽");

        dialogueText.text =
            "* 미궁의 길이 여러 방향으로 이어지고 있다.";
    }

    private void StartMazeBossEncounter()
    {
        // 보스 이벤트가 이미 시작되었다면 중복 실행 방지
        if (mazeBossEventStarted)
            return;

        if (battleManager == null || dialogueManager == null)
        {
            Debug.LogError("보스 이벤트에 필요한 매니저가 없습니다.");
            return;
        }

        mazeBossEventStarted = true;

        // 보스 등장 중 이동 불가
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
                "* 미궁의 끝에 거대한 철문이 나타났다.",
                "유나: 저기가... 출구인가?",
                "* 하지만 철문 앞에는 거대한 형체가 서 있었다.",
                "* 그것은 마치 누군가의 접근을 기다리고 있었던 것처럼 움직이지 않았다.",
                "유나: 당신이 이 미궁의 수호자야...?",
                "* 수호자가 천천히 유나를 향해 돌아섰다.",
                "* 미궁의 최종 보스가 나타났다!"
            },
            () =>
            {
                battleManager.StartBattle();
            }
        );
    }
    public void OnMazeBossVictory()
    {
        if (currentRoom != RoomType.MazeBossRoom)
            return;

        if (mazeBossDefeated)
            return;

        mazeBossDefeated = true;

        // 철문 앞으로 이동
        currentRoom = RoomType.MazeExit;
        ShowRoom();

        // 승리 대사 중 철문 열기 버튼 숨기기
        frontButton.SetActive(false);

        // 승리 대사를 한 문장씩 출력
        dialogueManager.StartDialogue(
            new string[]
            {
            "* 미궁의 수호자가 마침내 무너졌다.",
            "유나: \"하아... 드디어 쓰러뜨렸어.\"",
            "* 미궁을 뒤덮었던 불길한 기운이 사라졌다.",
            "* 유나는 숨을 고른 뒤 거대한 철문 앞으로 다가갔다.",
            "유나: \"이 문을 열면... 정말 밖으로 나갈 수 있는 걸까?\""
            },
            () =>
            {
                // 대사가 끝나면 철문 열기 버튼 표시
                if (currentRoom == RoomType.MazeExit &&
                    !mazeExitDoorOpened)
                {
                    frontButton.SetActive(true);
                    SetMazeButtonLabel(frontButton, "철문 열기");
                }
            }
        );
    }



    private void OpenMazeExitDoor()
    {
        // 출구가 아니라면 실행하지 않음
        if (currentRoom != RoomType.MazeExit)
            return;

        // 이미 열렸거나 개방 중이라면 실행하지 않음
        if (mazeExitDoorOpened || mazeExitDoorOpening)
            return;

        mazeExitDoorOpening = true;

        // 대사 중에는 열기 버튼 숨기기
        frontButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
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
            },

            () =>
            {
                mazeExitDoorOpened = true;
                mazeExitDoorOpening = false;

                ShowRoom();

                dialogueText.text =
                    "* 열린 철문 너머에서 낯선 기운이 흘러나온다.";
            }
        );
    }


    private void PassMazeExitDoor()
    {
        // 현재 장소가 미궁 출구인지 확인
        if (currentRoom != RoomType.MazeExit)
            return;

        // 철문이 열리지 않았다면 통과 불가
        if (!mazeExitDoorOpened)
            return;

        // 요정이 있는 장소로 이동
        currentRoom = RoomType.MazeFairyEncounter;
        ShowRoom();

        // 대사 진행 중 방향 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        // 철문을 통과한 직후의 대사
        dialogueManager.StartDialogue(
            new string[]
            {
                "* 유나는 조심스럽게 열린 철문을 통과했다.",
                "* 차가운 바람이 얼굴을 스쳐 지나간다.",
                "유나: \"여긴... 어디지?\"",
                "* 주변은 짙은 안개로 뒤덮여 있다.",
                "* 그 순간, 안개 너머에서 작은 빛이 반짝였다.",
                "유나: \"...누구 있어?\""
            },
            () =>
            {
                // 마지막 대사가 끝나면 앞으로 버튼 표시
                if (currentRoom == RoomType.MazeFairyEncounter)
                {
                    frontButton.SetActive(true);
                    SetMazeButtonLabel(frontButton, "앞으로");
                }
            }
        );
    }

    private void StartFairyEnding()
    {
        // 엔딩 중복 실행 방지
        if (fairyEndingStarted)
            return;

        fairyEndingStarted = true;

        // 방향 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
                "* 안개 너머에서 작은 빛이 모습을 드러냈다.",
                "* 빛 속에는 날개를 가진 요정의 실루엣이 보였다.",
                "유나: \"당신은... 누구세요?\"",
                "요정: \"...이정도면 훌륭한데..?\"",
                "요정: \"....앞날이 어떻게 될진 모르겠지만, 만족해.\"",
                "요정: \"좋아, 이방인. 따라오라고.\""
            },
            () =>
            {
                dialogueText.text =
                    "OUTSIDE\nTo Be Continued";
            }
        );
    }

    private void CheckMazeEncounter()
    {
        if (currentRoom != RoomType.MazeExploration ||
            mazeEncounterActive ||
            encounterManager == null)
        {
            return;
        }

        if (battleManager != null && battleManager.isGameOver)
            return;

        // 기존 EncounterManager로 무작위 결과 판정
        EncounterManager.EncounterType result =
            encounterManager.CheckEncounter();

        // 아무 이벤트도 발생하지 않은 경우
        if (result == EncounterManager.EncounterType.None)
            return;

        mazeEncounterActive = true;

        // 이벤트 진행 중 방향 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        switch (result)
        {
            case EncounterManager.EncounterType.Trap:
                {
                    // 함정 회피 확률 판정
                    bool dodged = Random.value < mazeTrapDodgeChance;

                    if (dodged)
                    {
                        dialogueManager.StartDialogue(
                            new string[]
                            {
                                "* 갑자기 발밑에서 이상한 소리가 들렸다.",
                                "* 바닥에서 날카로운 가시가 튀어나왔다!",
                                "유나: \"위험해!\"",
                                "* 유나는 재빨리 몸을 피했다.",
                                "* 함정을 회피했다! 피해를 받지 않았다."
                            },
                            () =>
                            {
                                FinishMazeEncounter();
                            }
                        );
                    }
                    else
                    {
                        // 회피 실패 시 6~15 랜덤 피해
                        int randomDamage = Random.Range(6, 15);

                        playerStatus.TakeDamage(randomDamage);

                        dialogueManager.StartDialogue(
                            new string[]
                            {
                                "* 갑자기 발밑에서 이상한 소리가 들렸다.",
                                "* 바닥에서 날카로운 가시가 튀어나왔다!",
                                "유나: \"아얏! 피하지 못했어!\"",
                                $"* HP가 {randomDamage} 감소했다."
                            },
                            () =>
                            {
                                FinishMazeEncounter();
                            }
                        );
                    }

                    break;
                }


            case EncounterManager.EncounterType.Item:
                {
                    dialogueManager.StartDialogue(
                        new string[]
                        {
                    "* 미궁 한쪽에서 작은 보따리를 발견했다.",
                    "유나: \"누가 이런 걸 두고 갔지?\"",
                    "* 안에는 회복 물약이 들어 있었다.",
                    "* 회복 물약을 획득했다."
                        },
                        () =>
                        {
                            inventoryManager.AddItem("회복 물약");
                            FinishMazeEncounter();
                        }
                    );

                    break;
                }

            case EncounterManager.EncounterType.Enemy:
                {
                    dialogueManager.StartDialogue(
                        new string[]
                        {
                    "* 미궁 깊은 곳에서 발소리가 들린다.",
                    "* 어둠 속에서 무언가 모습을 드러냈다.",
                    "유나: \"뭐야... 적이잖아!\"",
                    "* 적이 유나를 향해 달려들었다!"
                        },
                        () =>
                        {
                            battleManager.StartBattle();
                        }
                    );

                    break;
                }

            default:
                {
                    FinishMazeEncounter();
                    break;
                }
        }
    }

    private bool TryStartMazeRestArea()
    {
        // 일반 미궁 탐험 중에만 발생
        if (currentRoom != RoomType.MazeExploration)
            return false;

        // 다른 이벤트가 진행 중이면 발생하지 않음
        if (mazeRestActive || mazeEncounterActive)
            return false;

        // 미궁에 처음 진입한 직후에는 발생하지 않음
        if (mazeMoveCount < 5)
            return false;

        // 마지막 휴식 공간 이후 8턴 동안 재등장 방지
        if(mazeMoveCount - lastMazeRestMoveCount <= 8)
        {
            return false;
        }

        // 휴식 공간 이미지가 없다면 실행하지 않음
        if (mazeRestAreaBackground == null)
            return false;

        // 15% 확률 판정
        if (Random.value >= mazeRestChance)
            return false;

        // 이번 휴식 공간의 이동 횟수 기록
        lastMazeRestMoveCount = mazeMoveCount;

        mazeRestActive = true;

        // 휴식 공간 배경으로 변경
        backgroundImage.sprite = mazeRestAreaBackground;

        // 대사 진행 중 이동 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
                "* 미궁을 걷던 중 작은 공간을 발견했다.",
                "* 이곳에는 따뜻한 빛이 희미하게 퍼져 있다.",
                "유나: 여긴... 다른 곳보다 조용하네.",
                "* 주변에서는 적의 기척이 느껴지지 않는다.",
                "유나: 잠깐 쉬어 가도 괜찮겠어.",
                "* 유나는 잠시 앉아 지친 몸을 쉬었다."
            },
            () =>
            {
                if (currentRoom != RoomType.MazeExploration ||
                    !mazeRestActive)
                    return;

                // 회복 전 HP 저장
                int beforeHP = playerStatus.currentHP;

                // 플레이어 HP 회복
                playerStatus.Heal(mazeRestHealAmount);

                // 실제 회복량 계산
                int healedHP = playerStatus.currentHP - beforeHP;

                if (healedHP > 0)
                {
                    dialogueText.text =
                        $"* 휴식을 취해 HP가 {healedHP} 회복되었다.";
                }
                else
                {
                    dialogueText.text =
                        "* 체력이 이미 가득 차 있다.";
                }

                // 다시 탐험할 수 있도록 버튼 표시
                frontButton.SetActive(true);
                SetMazeButtonLabel(frontButton, "탐험 계속");
            }
        );

        return true;
    }

    private bool TryStartMazeTreasureArea()
    {
        // 일반 미궁에서만 발생
        if (currentRoom != RoomType.MazeExploration)
            return false;

        // 다른 이벤트 중에는 발생하지 않음
        if (mazeRestActive || mazeEncounterActive ||
            mazeTreasureActive)
            return false;

        // 미궁 진입 직후에는 등장하지 않음
        if (mazeMoveCount < 3)
            return false;

        // 마지막 보물상자 이후 3턴 제한
        if (mazeMoveCount - lastMazeTreasureMoveCount <= 6)
            return false;

        // 배경 및 인벤토리 연결 확인
        if (mazeTreasureBackground == null ||
            inventoryManager == null)
            return false;

        // 보물상자 등장 확률 판정
        if (Random.value >= mazeTreasureChance)
            return false;

        lastMazeTreasureMoveCount = mazeMoveCount;
        mazeTreasureActive = true;
        mazeTreasureOpened = false;
        mazeTreasureOpening = false;

        // 보물상자 배경 표시
        backgroundImage.sprite = mazeTreasureBackground;

        // 방향 버튼 숨기기
        leftButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        // 상자를 열 수 있는 버튼 표시
        frontButton.SetActive(true);
        SetMazeButtonLabel(frontButton, "상자 열기");

        dialogueText.text =
            "* 미궁 한쪽에서 오래된 보물상자를 발견했다.";

        return true;
    }

    private bool TryStartMazeGambler()
    {
        // 일반 미궁 탐험 중에만 등장
        if (currentRoom != RoomType.MazeExploration)
            return false;

        // 이미 등장했다면 다시 등장하지 않음
        if (mazeGamblerAppeared)
            return false;

        // 다른 이벤트 진행 중이라면 등장하지 않음
        if (mazeRestActive ||
            mazeTreasureActive ||
            mazeEncounterActive ||
            mazeGamblerPhase != MazeGamblerPhase.None)
            return false;

        // 10턴이 지난 뒤부터 등장 가능
        if (mazeMoveCount < mazeGamblerStartMove)
            return false;

        // 등장에 필요한 매니저 확인
        if (dialogueManager == null ||
            inventoryManager == null ||
            playerStatus == null)
            return false;

        // 랜덤 등장 확률 판정
        if (Random.value >= mazeGamblerChance)
            return false;

        // 등장한 순간 기록
        // 이후에는 다시 등장하지 않음
        mazeGamblerAppeared = true;

        mazeGamblerPhase = MazeGamblerPhase.Talking;

        HideMazeGamblerButtons();

        ShowGamblerImage();

        dialogueManager.StartDialogue(
            new string[]
            {
            "* 미궁의 한쪽에서 낯선 인물이 모습을 드러냈다.",
            "* 그는 손에 윷가락 하나를 들고 있었다.",
            "도박꾼: \"어서 오게, 이방인.\"",
            "도박꾼: \"나와 재미있는 승부를 해보지 않겠나?\"",
            "도박꾼: \"모 아니면 도. 운을 시험해 보라고.\""
            },
            () =>
            {
                ShowMazeGamblerChoices(false);
            }
        );

        return true;
    }

    private void ShowGamblerImage()
    {
        if (gamblerImage == null)
            return;

        gamblerImage.SetActive(true);

        if (gamblerCanvasGroup != null)
        {
            gamblerCanvasGroup.alpha = 1f;
        }

        gamblerImage.transform.localScale = Vector3.one;
    }

    private IEnumerator FadeOutGamblerImage()
    {
        if (gamblerImage == null)
            yield break;

        if (gamblerCanvasGroup == null)
        {
            gamblerImage.SetActive(false);
            yield break;
        }

        float elapsed = 0f;
        Vector3 startScale = Vector3.one;
        Vector3 endScale = Vector3.one * gamblerShrinkScale;

        while (elapsed < gamblerFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / gamblerFadeDuration;

            gamblerCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            gamblerImage.transform.localScale = Vector3.Lerp(startScale, endScale, t);

            yield return null;
        }

        gamblerCanvasGroup.alpha = 0f;
        gamblerImage.transform.localScale = endScale;
        gamblerImage.SetActive(false);
    }

    private void HideMazeGamblerButtons()
    {
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);
    }

    private void ShowMazeGamblerChoices(bool secondGame)
    {
        HideYutResult();

        mazeGamblerPhase = secondGame
            ? MazeGamblerPhase.SecondChoice
            : MazeGamblerPhase.FirstChoice;

        leftButton.SetActive(true);
        rightButton.SetActive(true);
        frontButton.SetActive(false);
        backButton.SetActive(false);

        SetMazeButtonLabel(
            leftButton,
            secondGame ? "더 도전한다" : "승부한다"
        );

        SetMazeButtonLabel(
            rightButton,
            secondGame ? "그만둔다" : "거절한다"
        );

        dialogueText.text = secondGame
            ? "도박꾼: \"혹시 더 큰 보상을 원해? 위험은 커질 거야.\""
            : "* 도박꾼의 제안을 받아들이겠는가?";
    }


    private void PlayMazeGamblerFirst()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();
        HideYutResult();

        // 결과만 미리 결정 (0: 모, 1: 도)
        bool isMo = Random.Range(0, 2) == 0;

        // 아직 HP와 아이템은 변경하지 않음
        int damage = 0;

        if (!isMo)
        {
            // 적용 예정 피해량만 계산
            damage = Mathf.Min(
                10,
                Mathf.Max(0, playerStatus.currentHP - 1)
            );
        }

        // 결과 공개를 기다리는 상태로 저장
        pendingYutIsMo = isMo;
        pendingYutRound = 1;
        pendingYutDamage = damage;
        yutResultPending = true;

        dialogueManager.StartDialogue(
            new string[]
            {
            "* 유나는 조심스럽게 윷가락을 집어 들었다.",
            "* 그리고 바닥을 향해 던졌다.",
            isMo
                ? "* 결과는 모!"
                : "* 결과는 도!",
            isMo
                ? "도박꾼: \"축하하네! 회복 물약을 하나 주지.\""
                : $"도박꾼: \"아쉽군! 네 체력을 가져가지.\""
            },
            () =>
            {
                ShowMazeGamblerChoices(true);
            }
        );
    }


    private void PlayMazeGamblerSecond()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();
        HideYutResult();

        // 결과만 미리 결정 (0: 모, 1: 빽도)
        bool isMo = Random.Range(0, 2) == 0;

        int damage = 0;
        int healedHP = 0;

        if (isMo)
        {
            // 실제 회복은 아직 하지 않고 예정 회복량 계산
            healedHP = Mathf.Min(
                25,
                Mathf.Max(0,
                    playerStatus.maxHP - playerStatus.currentHP)
            );
        }
        else
        {
            // 실제 피해는 아직 주지 않고 예정 피해량 계산
            damage = Mathf.Min(
                20,
                Mathf.Max(0, playerStatus.currentHP - 1)
            );
        }

        pendingYutIsMo = isMo;
        pendingYutRound = 2;
        pendingYutDamage = damage;
        yutResultPending = true;

        dialogueManager.StartDialogue(
            new string[]
            {
            "도박꾼: \"키히히. 그럼 좋아.\"",
            "* 도박꾼은 윷가락 하나를 들더니 앞 면에 \"X\"를 치고 유나에게 건넸다.",
            "도박꾼: \"모 아니면 도가 아닌 모 아니면 빽도로!\"",
            "도박꾼: \"빽도가 나오면 더 큰 위험을 감수해야 할 거다. 자, 던져!\"",
            "* 유나는 다시 한번 윷가락을 던졌다.",
            isMo ? "* 결과는 모!" : "* 결과는 빽도!",
            isMo
                ? $"* 회복 물약 1개를 획득하고 HP를 {healedHP} 회복했다."
                : $"* HP가 {damage} 감소했다."
            },
            () =>
            {
                StartMazeGamblerFarewell();
            }
        );
    }


    private void ApplyPendingYutResult()
    {
        // 결과를 이미 적용했다면 중복 처리하지 않음
        if (!yutResultPending)
            return;

        if (playerStatus == null || inventoryManager == null)
            return;

        // 한 번만 적용
        yutResultPending = false;

        if (pendingYutIsMo)
        {
            // 모: 승리 보상
            inventoryManager.AddItem("회복 물약");

            // 두 번째 승부에서 승리하면 HP도 회복
            if (pendingYutRound == 2)
            {
                playerStatus.Heal(25);
            }
        }
        else
        {
            // 도 또는 빽도: HP 감소
            int damage = Mathf.Min(
                pendingYutDamage,
                Mathf.Max(0, playerStatus.currentHP - 1)
            );

            if (damage > 0)
            {
                playerStatus.TakeDamage(damage);
            }
        }

        pendingYutRound = 0;
        pendingYutDamage = 0;
    }



    private void ShowYutResult(bool isMo)
    {
        if (yutResultImage == null ||
            yutResultImageObject == null)
            return;

        Sprite selectedSprite = isMo
            ? yutMoSprite
            : yutDoSprite;

        if (selectedSprite == null)
            return;

        yutResultImage.sprite = selectedSprite;
        yutResultImageObject.SetActive(true);
    }

    private void HideYutResult()
    {
        if (yutResultImageObject != null)
            yutResultImageObject.SetActive(false);
    }

    private void PlayYutThrowSound()
    {
        if (yutAudioSource != null &&
            yutThrowSound != null)
        {
            yutAudioSource.PlayOneShot(yutThrowSound);
        }
    }


    private void HandleYutDialogueLine(string line)
    {
        // 미궁 도박꾼 이벤트에서만 동작
        if (currentRoom != RoomType.MazeExploration ||
            mazeGamblerPhase != MazeGamblerPhase.Talking)
            return;

        // 윷을 던지는 순간
        if (line.Contains("바닥을 향해 던졌다") ||
            line.Contains("다시 한번 윷가락을 던졌다"))
        {
            HideYutResult();
            PlayYutThrowSound();
        }
        // 모 결과 공개
        else if (line.Contains("결과는 모!"))
        {
            ShowYutResult(true);

            // 여기서 아이템 지급 / HP 회복
            ApplyPendingYutResult();
        }
        // 도 결과 공개
        else if (line.Contains("결과는 도!"))
        {
            ShowYutResult(false);

            // 여기서 HP 감소
            ApplyPendingYutResult();
        }
        // 빽도 결과 공개
        else if (line.Contains("결과는 빽도!"))
        {
            // 빽도 전용 이미지는 아직 없음
            HideYutResult();

            // 여기서 HP 감소
            ApplyPendingYutResult();
        }
    }

    // 첫 제안을 거절한 경우
    private void DeclineMazeGambler()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();

        dialogueManager.StartDialogue(
            new string[]
            {
            "도박꾼: \"시시한 놈이네.\"",
            "* 도박꾼은 기척도 없이 사라졌다."
            },
            () =>
            {
                ShowMazeGamblerContinue();
            }
        );
    }



    // 승부에 참여한 뒤 작별하는 경우
    private void StartMazeGamblerFarewell()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();

        dialogueManager.StartDialogue(
            new string[]
            {
            "유나: \"근데 당신은 누구세요?\"",
            "도박꾼: \"나? 신경쓰지 말게. 가던 길이나 가라고, 이방인.\"",
            "* 그리고 주인은 유나가 더 말할 틈도 없이 곧바로 사라졌다."
            },
            () =>
            {
                ShowMazeGamblerContinue();
            }
        );
    }

    // 도박꾼 이벤트 종료 후 탐험 버튼 표시
    private void ShowMazeGamblerContinue()
    {
        if (currentRoom != RoomType.MazeExploration)
            return;

        mazeGamblerPhase = MazeGamblerPhase.ReadyToLeave;

        // 도박꾼이 떠났으므로 이미지 숨기기
        if (gamblerImage != null)
        {
            StartCoroutine(FadeOutGamblerImage());
        }

        HideMazeGamblerButtons();

        frontButton.SetActive(true);
        SetMazeButtonLabel(frontButton, "탐험 계속");

        dialogueText.text =
            "* 도박꾼이 사라졌다. 다시 길을 떠날 수 있다.";
    }


    // 미궁 보물상자 열기
    private void OpenMazeTreasure()
    {
        if (currentRoom != RoomType.MazeExploration ||
            !mazeTreasureActive ||
            mazeTreasureOpened ||
            mazeTreasureOpening)
            return;

        mazeTreasureOpening = true;

        // 상자 개방 대사 중 버튼 숨기기
        frontButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
                "* 유나는 조심스럽게 보물상자를 열었다.",
                "* 끼이이익...",
                "* 상자 안에서 작은 물약 두 병을 발견했다.",
                "유나: \"회복 물약이 두 개나 있네!\"",
                "* 회복 물약 2개를 획득했다."
            },
            () =>
            {
                if (currentRoom != RoomType.MazeExploration ||
                    !mazeTreasureActive)
                    return;

                // 아이템 지급
                // 보물상자 보상: 회복 물약 2개
                inventoryManager.AddItem(mazeTreasureItemName);
                inventoryManager.AddItem(mazeTreasureItemName);

                mazeTreasureOpened = true;
                mazeTreasureOpening = false;

                dialogueText.text =
                    "* 보물상자는 텅 비었다.";

                // 탐험 재개 버튼 표시
                frontButton.SetActive(true);
                SetMazeButtonLabel(frontButton, "탐험 계속");
            }
        );
    }


    // 미궁 종료
    private void FinishMazeEncounter()
    {
        mazeEncounterActive = false;

        if (currentRoom != RoomType.MazeExploration)
            return;

        if (battleManager != null && battleManager.isGameOver)
            return;

        // 현재 배경에 맞게 방향 버튼 복구
        ShowMazeRoom();
    }



    private void SetMazeButtonLabel(GameObject button, string label)
    {
        if (button == null)
            return;

        TMP_Text buttonText =
            button.GetComponentInChildren<TMP_Text>(true);

        if (buttonText != null)
            buttonText.text = label;
    }



    private void RefreshDataInspectButton()
    {
        if (houseInspectButton == null ||
            currentRoomData == null ||
            currentRoomData.inspectActions == null ||
            currentRoomData.inspectActions.Length == 0)
            return;

        bool hasAction = TryGetNextInspect(
            out RoomInspectAction action,
            out string actionID
        );

        houseInspectButton.SetActive(
            hasAction && !dataInspectPlaying
        );

        if (!hasAction || dataInspectPlaying)
            return;

        TMPro.TMP_Text buttonText =
            houseInspectButton.GetComponentInChildren
            <TMPro.TMP_Text>(true);

        if (buttonText != null)
        {
            buttonText.text = action.buttonText;
        }
    }

    // 조사 버튼 변경
    private void RefreshMansionInspectButton()
    {
        if (houseInspectButton == null)
            return;

        // 거실에서 조사 가능한 상태
        bool canInspectLivingRoom =
            currentRoom == RoomType.BeyondDoor &&
            beyondDoorStoryCompleted &&
            !beyondDoorStoryPlaying &&
            !houseInspectPlaying &&
            !fuseInspectPlaying &&
            (!houseClueFound || !spareFuseCollected);

        // 사진 조사
        bool canInspectPhoto =
            canInspectLivingRoom &&
            !houseClueFound;

        // 예비 퓨즈 조사
        bool canInspectFuse =
            canInspectLivingRoom &&
            houseClueFound &&
            !spareFuseCollected;

        // 서재 조사
        bool canInspectStudy =
            currentRoom == RoomType.MansionStudy;

        bool canInspectGenerator =
            currentRoom == RoomType.MansionGeneratorRoom &&
            !generatorRepairPlaying;

        // 화장실 조사
        bool canInspectBathroom =
            currentRoom == RoomType.MansionBathroom &&
            !bathroomHealCollected &&
            !mansionItemInspectPlaying;

        bool showButton =
            canInspectPhoto ||
            canInspectFuse ||
            canInspectStudy ||
            canInspectBathroom ||
            canInspectGenerator;

        houseInspectButton.SetActive(showButton);

        if (!showButton)
            return;

        TMPro.TMP_Text buttonText =
            houseInspectButton.GetComponentInChildren<TMPro.TMP_Text>(true);

        // 버튼 문구 설정
        if (buttonText == null)
            return;

        if (canInspectPhoto)
            buttonText.text = "사진 조사";

        else if (canInspectFuse)
            buttonText.text = "테이블 조사";

        else if (canInspectStudy)
            buttonText.text = "책상 조사";

        else if (canInspectBathroom)
            buttonText.text = "수납장 조사";

        else if (canInspectGenerator)
        {
            buttonText.text = mansionPowerRestored
                ? "발전기 확인"
                : "발전기 조사";
        }

        // 저택 거실 조사 대상에 따라 버튼 위치 변경
        if (currentRoom == RoomType.BeyondDoor &&
            uiLayout != null)
        {
            if (canInspectPhoto)
            {
                // 사진 조사 위치
                uiLayout.UpdateLivingRoomInspectPosition(true);
            }
            else if (canInspectFuse)
            {
                // 테이블 조사 위치
                uiLayout.UpdateLivingRoomInspectPosition(false);
            }
        }
    }


    void HandleEncounter(EncounterManager.EncounterType type)
    {
        backButton.SetActive(false);
        switch (type)
        {

            case EncounterManager.EncounterType.Item:

                if (!inventoryManager.HasItem("낡은 단검"))
                {
                    // 단검 획득
                    inventoryManager.AddItem("낡은 단검");

                    dialogueManager.StartDialogue(
                        new string[]
                        {
                            "* 나무 아래에서 작은 상자를 발견했다.",
                            "* 상자 안에는 낡은 단검이 들어 있었다.",
                            "유나: \"이건 나중에 쓸 수 있을 것 같아.\"",
                            "* 낡은 단검을 획득했다.",
                            "유나: \"이제 더 둘러볼 건 없는 것 같아.\"",
                            "유나: \"일단 갈림길로 돌아가자.\""
                        },
                        () =>
                        {
                            // 대사가 끝나면 갈림길로 자동 이동
                            currentRoom = RoomType.ForestCrossroad;

                            // 갈림길 화면 갱신
                            ShowRoom();
                        }
                    );
                }
                else
                {
                    dialogueManager.StartDialogue(
                        new string[]
                        {
                            "* 나무 아래 작은 상자를 발견했다.",
                            "* 하지만 상자 안은 아무것도 없었다."
                        },
                        () =>
                        {
                            backButton.SetActive(true);
                        }
                    );
                }

                break;


            case EncounterManager.EncounterType.Trap:
            dialogueManager.StartDialogue(new string[]
                {
                    "* 갑자기 발밑에서 무언가 움직였다!",
                    "* 숨겨진 가시 잎이 당신을 덮쳤다!",
                    "유나: 아얏!",
                    "* ... 당신은 상처를 입었다."
                },
                () =>
                {
                    frontButton.SetActive(true);
                }
            );

            playerStatus.TakeDamage(10);
            break;

            case EncounterManager.EncounterType.Enemy:

                // 전투 인카운터 발생시 돌아가기 비활성화
                backButton.SetActive(false);
                dialogueManager.StartDialogue(new string[]
                {
                    "* 숲속에서 이상한 기척이 느껴진다.",
                    "* 어둠 속에서 누군가 모습을 드러냈다.",
                    "유나: 누구야...?",
                    "* 몬스터가 당신을 덮쳤다!"
                },
                () =>
                {
                    battleManager.StartBattle();
                }
            );
            break;
        }
    }

    public void InspectForestDoor()
    {
        // 숲의 문에서만 실행
        if (!HasRoomEvent(RoomEventType.ForestDoor))
            return;

        // 이미 열린 문
        if (forestDoorOpened)
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                "* 문은 이미 열려 있다.",
                "유나: \"이제 안으로 들어갈 수 있겠어.\""
                }
            );
            return;
        }

        // 낡은 단검이 없는 경우
        if (!inventoryManager.HasItem("낡은 단검"))
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                "* 문은 굳게 잠겨 있다.",
                "* 잠금장치에는 좁은 틈이 보인다.",
                "유나: \"틈을 벌릴 도구가 있으면 열 수 있을 것 같아.\""
                }
            );
            return;
        }

        // 낡은 단검만 있으면 문 개방 가능
        doorButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
            "* 유나는 낡은 단검을 꺼냈다.",
            "* 문 옆의 낡은 잠금장치에 단검을 끼웠다.",
            "* 힘을 주자 잠금장치에서 금속이 부딪히는 소리가 났다.",
            "* 철컥!",
            "* 굳게 닫혀 있던 문이 천천히 열린다.",
            "유나: \"열렸어...!\""
            },
            () =>
            {
                forestDoorOpened = true;

                Debug.Log("숲속의 문을 열었다.");

                ShowRoom();

                // 기존 공포 연출 유지
                if (horrorEffect != null)
                {
                    horrorEffect.PlayDoorEffect();
                }
            }
        );
    }



    public void InspectCabin()
    {
        // 오두막 내부에서만 조사 가능
        if (currentRoom != RoomType.CabinEntrance)
            return;

        if (!HasRoomEvent(RoomEventType.CabinClue))
            return;

        // 조사 중 중복 실행 방지
        if (cabinInspectPlaying)
            return;

        cabinInspectPlaying = true;

        // 조사 진행 중 버튼 숨기기
        if (inspectButton != null)
            inspectButton.SetActive(false);

        if (backButton != null)
            backButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
            "* 오두막 안에는 먼지가 두껍게 쌓여 있다.",
            "* 낡은 책상과 부서진 가구들이 눈에 들어온다.",
            "유나: \"오랫동안 아무도 살지 않았나 봐...\"",
            "* 주변을 살펴보았지만 특별한 물건은 발견하지 못했다.",
            "유나: \"여기에는 더 볼 것이 없는 것 같아.\""
            },
            () =>
            {
                cabinInspectPlaying = false;

                // 여전히 오두막 내부에 있을 때만 버튼 복구
                if (currentRoom == RoomType.CabinEntrance)
                {
                    ShowRoom();
                }
            }
        );
    }

    private void PlayCrossroadClueEvent()
    {
        // 아직 단서를 발견하지 않았다면 실행하지 않음.
        if (!HasRoomEvent(RoomEventType.CrossroadClue) || !cabinClueFound || crossroadClueEventCompleted || crossroadClueEventPlaying)
        {
            return;
        }

        // 이벤트 진행 중임을 기록
        crossroadClueEventPlaying = true;

        // 대화 도중 이동하지 못하도록 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
                "유나: 오두막에서 발견한 문양...",
                "유나: 분명 어디선가 본 것 같은데...",
                "* 그 순간 숲 속에서 차가운 바람이 불어온다.",
                "유나: 혹시 숲속의 문과 관련이 있는 걸까?"
            },
            () =>
            {
                // 대화가 완료되었을 때만 완료 처리
                crossroadClueEventCompleted = true;
                crossroadClueEventPlaying = false;

                // 현재 장소의 일반 UI 복구
                ShowRoom();

                Debug.Log("갈림길 단서 이벤트 완료");
            }
        );
    }

    public void InspectHouse()
    {
        // BeyondDoor에서만 실행
        if(currentRoom != RoomType.BeyondDoor)
        {
            return;
        }

        // 첫 방문 스토리가 끝나야 조사 가능
        if (!beyondDoorStoryCompleted)
        {
            return;
        }

        // 이미 조사했거나 조사 중이라면 실행하지 않는다.
        if(houseClueFound || houseInspectPlaying)
        {
            return;
        }

        houseInspectPlaying = true;

        // 대사 진행 중에는 버튼을 숨긴다.
        if(houseInspectButton != null)
        {
            houseInspectButton.SetActive(false);
        }

        backButton.SetActive(false);

        string[] houseDialogues =
        {
            "* 거실 구석에 낡은 사진이 놓여 있다.",

            "유나: ... 이건 뭐지?",

            "* 유나는 먼지가 쌓인 액자를 들어 올렸다.",

            "* 사진 안에는 어떤 가족사진이 있었다.",

            "* 유나가 모르는 사람이었다.",

            "유나: 누구지...?",

            "유나: 더 찾아봐야겠어."
        };

        dialogueManager.StartDialogue(
            houseDialogues,
            () =>
            {
                // 사진 조사 완료
                houseClueFound = true;
                houseInspectPlaying = false;

                if (currentRoom == RoomType.BeyondDoor)
                {
                    // 조사 버튼은 다시 나타나지 않음.
                    if (houseInspectButton != null)
                    {
                        houseInspectButton.SetActive(false);
                    }

                    // 뒤로가기를 시도하지 않았다면 버튼 복구
                    backButton.SetActive(!beyondDoorReturnAttempted);

                    RefreshMansionInspectButton();
                }
            });
    }


    private void InspectLivingRoomTable()
    {
        if (currentRoom != RoomType.BeyondDoor ||
            !houseClueFound ||
            spareFuseCollected ||
            fuseInspectPlaying)
        {
            return;
        }

        fuseInspectPlaying = true;

        if (houseInspectButton != null)
        {
            houseInspectButton.SetActive(false);
        }

        string[] fuseDialogues =
        {
        "* 유나는 거실의 테이블을 살펴보았다.",
        "* 테이블 아래에서 작은 서랍을 발견했다.",
        "유나: \"뭔가 들어 있는데...?\"",
        "* 서랍 안에는 예비 퓨즈가 들어 있었다.",
        "유나: \"발전기를 수리할 때 필요하겠어.\"",
        "* 예비 퓨즈를 획득했다."
    };

        dialogueManager.StartDialogue(
            fuseDialogues,
            () =>
            {
                if (!spareFuseCollected)
                {
                    if (!inventoryManager.HasItem("예비 퓨즈"))
                    {
                        inventoryManager.AddItem("예비 퓨즈");
                    }

                    spareFuseCollected = true;
                }

                fuseInspectPlaying = false;

                if (currentRoom == RoomType.BeyondDoor)
                {
                    RefreshMansionInspectButton();
                }
            }
        );
    }

    private void InspectBathroomCabinet()
    {
        if (mansionItemInspectPlaying ||
            bathroomHealCollected)
            return;

        mansionItemInspectPlaying = true;

        if (houseInspectButton != null)
            houseInspectButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
            "* 유나는 세면대 아래의 수납장을 열었다.",
            "* 안쪽에는 오래된 수건과 작은 약병이 있었다.",
            "유나: \"이건 아직 사용할 수 있겠어.\"",
            "* 회복 물약을 획득했다."
            },
            () =>
            {
                if (!bathroomHealCollected)
                {
                    inventoryManager.AddItem(
                        bathroomHealItemName
                    );

                    bathroomHealCollected = true;
                }

                mansionItemInspectPlaying = false;

                if (currentRoom == RoomType.MansionBathroom)
                    RefreshMansionInspectButton();
            }
        );
    }

    private void InspectGenerator()
    {
        if (generatorRepairPlaying)
            return;

        generatorRepairPlaying = true;

        if (houseInspectButton != null)
            houseInspectButton.SetActive(false);

        // 이미 전력을 복구한 경우
        if (mansionPowerRestored)
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                "* 발전기가 정상적으로 작동하고 있다.",
                "유나: \"이제 다른 곳을 확인해 보자.\""
                },
                FinishGeneratorInspect
            );

            return;
        }

        // 예비 퓨즈가 없는 경우
        if (!inventoryManager.HasItem("예비 퓨즈"))
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                "* 오래된 발전기가 멈춰 있다.",
                "* 내부의 퓨즈가 손상된 것 같다.",
                "유나: \"교체할 퓨즈가 필요하겠어.\""
                },
                FinishGeneratorInspect
            );

            return;
        }

        // 예비 퓨즈가 있는 경우
        dialogueManager.StartDialogue(
            new string[]
            {
            "* 유나는 발전기의 덮개를 열었다.",
            "* 손상된 퓨즈를 발견했다.",
            "유나: \"이걸 교체하면 되겠어.\"",
            "* 예비 퓨즈를 끼워 넣었다.",
            "* 발전기의 스위치를 올렸다.",
            "* ...",
            "* 발전기가 다시 작동하기 시작했다!",
            "유나: \"됐다! 전기가 돌아왔어!\""
            },
            () =>
            {
                if (inventoryManager.RemoveItem("예비 퓨즈"))
                {
                    mansionPowerRestored = true;
                    Debug.Log("저택 전력 복구 완료!");
                }

                FinishGeneratorInspect();

                if (mansionPowerRestored &&
                    currentRoom == RoomType.MansionGeneratorRoom)
                {
                    ShowRoom();
                }
            }
        );
    }

    private void FinishGeneratorInspect()
    {
        generatorRepairPlaying = false;

        if (currentRoom == RoomType.MansionGeneratorRoom)
        {
            RefreshMansionInspectButton();
        }
    }


    public void InspectCurrentMansionRoom()
    {

        // 발전기실 조사
        if (currentRoom == RoomType.MansionGeneratorRoom)
        {
            InspectGenerator();
            return;
        }

        // RoomData에 조사 이벤트가 등록되어 있으면
        // 데이터 기반 조사 시스템을 우선 사용
        if (TryGetNextInspect(
            out RoomInspectAction action,
            out string actionID))
        {
            InspectRoomDataEvent();
            return;
        }

        if (mansionItemInspectPlaying)
        {
            return;
        }

        switch (currentRoom)
        {
            // 1층 거실
            case RoomType.BeyondDoor:
                {
                    if(!beyondDoorStoryCompleted ||
                        beyondDoorStoryPlaying ||
                        houseInspectPlaying ||
                        fuseInspectPlaying)
                    {
                        return;
                    }

                    // 기존 사진 조사 기능 사용
                    if (!houseClueFound)
                    {
                        // 처음에는 기존 사진 조사
                        InspectHouse();
                    }
                    else if (!spareFuseCollected)
                    {
                        // 사진 조사 이후 테이블 조사
                        InspectLivingRoomTable();
                    }

                    break;
                }

            // 2층 서재
            case RoomType.MansionStudy:
                {
                    // 기존 서재 조사 기능 사용
                    if (studyInspectController != null)
                    {
                        studyInspectController.InspectStudy();
                    }

                    break;
                }
            case RoomType.MansionBathroom:
                if (!bathroomHealCollected)
                {
                    InspectBathroomCabinet();
                }
                break;
        }
    }


    public void CaptureRoomState(SaveDto data)
    {
        if (data == null)
            return;

        // 현재 장소
        data.roomID = currentRoom.ToString();

        // 숲 진행 기록
        data.cabinClueFound = cabinClueFound;
        data.crossroadClueEventCompleted =
            crossroadClueEventCompleted;
        data.foggyStoryCompleted = foggyStoryCompleted;
        data.forestDoorOpened = forestDoorOpened;
        data.returnCharmGiven = returnCharmGiven;

        // 저택 진행 기록
        data.beyondDoorStoryCompleted =
            beyondDoorStoryCompleted;
        data.beyondDoorReturnAttempted =
            beyondDoorReturnAttempted;

        data.houseClueFound = houseClueFound;
        data.mansionStudyVisited = mansionStudyVisited;
        data.mansionBathroomVisited =
            mansionBathroomVisited;

        data.bathroomHealCollected =
            bathroomHealCollected;
        data.spareFuseCollected = spareFuseCollected;

        data.generatorDoorOpened = generatorDoorOpened;
        data.mansionPowerRestored = mansionPowerRestored;

        // 공통 조사 완료 기록
        data.completedInspectActions =
            new List<string>(completedInspectActions);

        // 미궁 진행 기록
        data.mazeBossDefeated = mazeBossDefeated;
        data.mazeBossEventStarted = mazeBossEventStarted;
        data.mazeExitDoorOpened = mazeExitDoorOpened;
    }

    // 저장·복원을 지원하는 장소인지 확인
    public bool CanRestoreSavedRoom(string roomID)
    {
        if (string.IsNullOrWhiteSpace(roomID))
            return false;

        if (!System.Enum.TryParse(
            roomID, true, out RoomType room) ||
            !System.Enum.IsDefined(typeof(RoomType), room))
            return false;

        if (FindRoomData(room) == null)
            return false;

        switch (room)
        {
            case RoomType.ForestPath:
            case RoomType.ForestCrossroad:
            case RoomType.ForestLeft:
            case RoomType.OldCabin:
            case RoomType.ForestDoor:
            case RoomType.CabinEntrance:

            case RoomType.BeyondDoor:
            case RoomType.MansionStudy:
            case RoomType.UpstairsLanding:
            case RoomType.MansionHallway:
            case RoomType.MansionBathroom:
            case RoomType.MansionBasementEntrance:
            case RoomType.MansionGeneratorRoom:

            case RoomType.MazeEntrance:
                return true;

            default:
                return false;
        }
    }

    // 지금 저장해도 되는지 확인
    public bool CanSaveGame()
    {
        if (!CanRestoreSavedRoom(currentRoom.ToString()))
            return false;

        if (battleManager != null &&
            (battleManager.isBattleActive ||
             battleManager.isGameOver))
            return false;

        // 진행 중인 주요 스토리 이벤트 차단
        if (crossroadClueEventPlaying ||
            beyondDoorStoryPlaying ||
            houseInspectPlaying ||
            mansionItemInspectPlaying ||
            fuseInspectPlaying ||
            generatorRepairPlaying ||
            generatorDoorOpening ||
            dataInspectPlaying)
            return false;

        return true;
    }



    public bool RestoreRoomState(SaveDto data)
    {
        if (!CanRestoreSavedRoom(data.roomID))
        {
            Debug.LogWarning("복원을 지원하지 않는 장소입니다.");
            return false;
        }

        if (data == null)
        {
            Debug.LogWarning("복원할 데이터가 없습니다.");
            return false;
        }

        // 1. 저장한 장소가 실제로 존재하는지 확인
        if (!System.Enum.TryParse(
                data.roomID, true, out RoomType savedRoom) ||
            !System.Enum.IsDefined(typeof(RoomType), savedRoom))
        {
            Debug.LogWarning("잘못된 저장 장소: " + data.roomID);
            return false;
        }

        // 2. 해당 장소의 RoomData 확인
        if (FindRoomData(savedRoom) == null)
        {
            Debug.LogWarning("RoomData가 없는 장소입니다: " + savedRoom);
            return false;
        }

        // 3. 현재 저장 시스템에서 지원하지 않는 장소 차단
        if (savedRoom == RoomType.MazeExploration ||
            savedRoom == RoomType.MazeBossRoom ||
            savedRoom == RoomType.MazeFairyEncounter)
        {
            Debug.LogWarning("현재 복원을 지원하지 않는 장소입니다.");
            return false;
        }

        // 4. 조사 기록 검사
        if (data.completedInspectActions == null)
        {
            Debug.LogWarning("조사 기록이 없습니다.");
            return false;
        }

        // 5. 숲 진행 상태 복원
        cabinClueFound = data.cabinClueFound;

        crossroadClueEventCompleted =
            data.crossroadClueEventCompleted;

        foggyStoryCompleted = data.foggyStoryCompleted;
        forestDoorOpened = data.forestDoorOpened;
        returnCharmGiven = data.returnCharmGiven;

        // 6. 저택 진행 상태 복원
        beyondDoorStoryCompleted =
            data.beyondDoorStoryCompleted;

        beyondDoorReturnAttempted =
            data.beyondDoorReturnAttempted;

        houseClueFound = data.houseClueFound;

        mansionStudyVisited = data.mansionStudyVisited;
        mansionBathroomVisited = data.mansionBathroomVisited;

        bathroomHealCollected = data.bathroomHealCollected;
        spareFuseCollected = data.spareFuseCollected;

        generatorDoorOpened = data.generatorDoorOpened;
        mansionPowerRestored = data.mansionPowerRestored;

        // 7. 조사 완료 기록 복원
        completedInspectActions =
            new HashSet<string>(data.completedInspectActions);

        // 8. 미궁 진행 상태 복원
        mazeBossDefeated = data.mazeBossDefeated;
        mazeBossEventStarted = data.mazeBossEventStarted;
        mazeExitDoorOpened = data.mazeExitDoorOpened;

        // 9. 진행 중인 임시 이벤트 상태 초기화
        crossroadClueEventPlaying = false;
        beyondDoorStoryPlaying = false;
        houseInspectPlaying = false;
        mansionItemInspectPlaying = false;
        fuseInspectPlaying = false;
        generatorRepairPlaying = false;
        generatorDoorOpening = false;

        mazeEncounterActive = false;
        mazeExitDoorOpening = false;

        // 10. 저장한 장소 적용
        currentRoom = savedRoom;

        // 11. 배경, 대사, 이동 버튼 갱신
        ShowRoom();

        Debug.Log("장소 복원 완료: " + currentRoom);

        return true;
    }


#if UNITY_EDITOR

    [ContextMenu("DEBUG - 체크포인트로 이동")]

    private void DebugMoveToCheckpoint()
    {
        if (!Application.isPlaying)
        {
            Debug.LogWarning("Play 모드에서 실행하세요.");
            return;
        }

        if (battleManager != null &&
            (battleManager.isBattleActive || battleManager.isGameOver))
        {
            Debug.LogWarning(
                "전투 중이거나 게임 오버 상태에서는 체크포인트 이동이 불가능합니다."
            );
            return;
        }

        // 기존 저택 디버그 설정
        beyondDoorStoryCompleted = true;
        beyondDoorStoryPlaying = false;
        houseInspectPlaying = false;

        // 미궁 체크포인트인지 검사
        bool isMazeCheckpoint =
            debugCheckpoint == DebugCheckpoint.MazeEntrance ||
            debugCheckpoint == DebugCheckpoint.MazeExploration ||
            debugCheckpoint == DebugCheckpoint.MazeBossRoom ||
            debugCheckpoint == DebugCheckpoint.MazeExit;

        if (isMazeCheckpoint)
        {
            // 이전 미궁 진행 상태 초기화
            mazeMoveCount = 0;
            currentMazeIndex = -1;
            mazeEncounterActive = false;
            mazeBossEventStarted = false;
            mazeBossDefeated = false;
            mazeRestActive = false;
            lastMazeRestMoveCount = -1000;
            mazeTreasureActive = false;
            mazeTreasureOpened = false;
            mazeTreasureOpening = false;
            lastMazeTreasureMoveCount = -1000;
            mazeGamblerAppeared = false;
            mazeGamblerPhase = MazeGamblerPhase.None;

            switch (debugCheckpoint)
            {
                // 기존 저택 체크포인트
                case DebugCheckpoint.MansionLivingRoom:
                    currentRoom = RoomType.BeyondDoor;
                    break;

                case DebugCheckpoint.UpstairsLanding:
                    currentRoom = RoomType.UpstairsLanding;
                    break;

                case DebugCheckpoint.MansionStudy:
                    currentRoom = RoomType.MansionStudy;
                    break;

                case DebugCheckpoint.MansionBathroom:
                    currentRoom = RoomType.MansionBathroom;
                    break;

                case DebugCheckpoint.MansionHallway:
                    currentRoom = RoomType.MansionHallway;
                    break;

                // 미궁 입구
                case DebugCheckpoint.MazeEntrance:
                    currentRoom = RoomType.MazeEntrance;
                    break;

                // 랜덤 미궁 탐험
                case DebugCheckpoint.MazeExploration:
                    currentRoom = RoomType.MazeExploration;

                    // 최초 미궁 배경 지정
                    currentMazeIndex = Random.Range(0, 5);
                    mazeMoveCount = 1;
                    break;

                // 최종 보스 방
                case DebugCheckpoint.MazeBossRoom:
                    currentRoom = RoomType.MazeBossRoom;
                    mazeMoveCount = mazeBossStartCount;
                    break;

                // 보스 처치 이후 철문 앞
                case DebugCheckpoint.MazeExit:
                    currentRoom = RoomType.MazeExit;
                    mazeBossDefeated = true;
                    break;
            }

            ShowRoom();

            // 보스 방으로 이동했다면 등장 이벤트 실행
            if (currentRoom == RoomType.MazeBossRoom)
            {
                StartMazeBossEncounter();
            }

            Debug.Log("체크포인트 이동: " + currentRoom);
        }
#endif
    }
}
