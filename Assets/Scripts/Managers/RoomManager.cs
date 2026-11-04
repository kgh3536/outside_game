using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoomManager : MonoBehaviour
{
    // 배경 이미지
    public Image backgroundImage;
    // 상태 텍스트
    public TMP_Text dialogueText;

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

    // 데이터 기반 레벨 디자인
    public RoomData forestPathData;
    public RoomData forestCrossroadData;

    // 선택 버튼
    public GameObject leftButton;
    public GameObject frontButton;
    public GameObject rightButton;
    public GameObject backButton;

    // 기타 버튼
    public GameObject inspectButton;
    public GameObject doorButton;

    private bool forestDoorOpened = false;

    // 깊은 숲에 들어갈 때마다 부적을 무한히 지급하지 않도록 하기 위함임.
    private bool returnCharmGiven = false;

    // 대사 중복 방지
    private bool foggyStoryCompleted = false;

    // 오두막에서 단서를 찾았는가?
    public bool cabinClueFound = false;

    // 칼림길의 단서 관련 대화를 완료했는가?
    public bool crossroadClueEventCompleted = false;

    private bool crossroadClueEventPlaying = false;

    // 마지막으로 인카운터를 검사한 장소
    private RoomType lastEncounterRoom;

    // 이전 장소 기록 여부
    private bool hasEncounterRoom = false;

    private void ApplyRoomBackground(RoomData roomData)
    {
        if(roomData == null)
        {
            Debug.LogWarning("RoomData가 연결되지 않았습니다.");
            return;
        }

        if(roomData.background == null)
        {
            Debug.LogWarning(
                roomData.roomID + "의 배경 이미지가 없습니다."
            );
            return;
        }

        // 기존 배경 Image 컴포넌트에 데이터 적용
        backgroundImage.sprite = roomData.background;

        Debug.Log(
            "RoomData 배경 적용: " + roomData.roomID
        );
    }

    private RoomData GetTargetRoom(string choiceText)
    {
        if(currentRoomData == null || currentRoomData.choices == null)
        {
            return null;
        }

        foreach(RoomChoice choice in currentRoomData.choices)
        {
            if(choice == null)
            {
                continue;
            }

            if(choice.choiceText == choiceText)
            {
                Debug.Log(
                    "[이동 목적지] " +
                    (choice.targetRoom != null
                        ? choice.targetRoom.name
                        : "None")
                );

                return choice.targetRoom;
            }

            Debug.Log(
                "[뒤로가기 검사] 현재 RoomType: " + currentRoom +
                " / 현재 RoomData: " +
                (currentRoomData != null ? currentRoomData.name : "None") +
                " / 선택한 방향: " + choiceText
            );
        }

        return null;
    }

    private bool TryGetRoomType(RoomData roomData, out RoomType roomType)
    {
        roomType = default(RoomType);

        if(roomData == null)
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

    private bool TryModeByChoice(string choiceText)
    {
        // 현재 RoomData에서 선택지 찾기
        RoomData targetRoom = GetTargetRoom(choiceText);

        if(targetRoom == null)
        {
            Debug.LogWarning(
                "이동할 장소가 없습니다: " + choiceText
            );
            return false;
        }

        // 기존 RoomType과 연결
        RoomType targetType;

        if(!TryGetRoomType(targetRoom, out targetType))
        {
            Debug.LogWarning(
                "RoomType 변환 실패: " + targetRoom.roomID
            );
            return false;
        }

        // 실제 장소 이동
        currentRoom = targetType;
        currentRoomData = targetRoom;

        // 기존 장소 갱신 및 이벤트 유지
        ShowRoom();

        Debug.Log(
            "데이터 기반 이동 성공: " + targetRoom.roomID
        );

        return true;
    }

    private RoomData FindRoomData(RoomType roomType)
    {
        if(allRooms == null)
        {
            return null;
        }

        foreach(RoomData room in allRooms)
        {
            if(room == null)
            {
                continue;
            }

            if(System.Enum.TryParse(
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
        if(currentRoomData == null)
        {
            Debug.LogWarning("현재 RoomData가 없습니다.");
            return;
        }

        // 일단 모든 방향 버튼 숨기기
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);
        
        if(currentRoomData.choices == null)
        {
            return;
        }

        // RoomData에 등록된 선택지만 표시
        foreach(RoomChoice choice in currentRoomData.choices)
        {
            if(choice == null || choice.targetRoom == null)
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

    private void ShowDefaultDialogue()
    {
        if(currentRoomData == null)
        {
            Debug.LogWarning("현재 RoomData가 없습니다.");
            return;
        }

        dialogueText.text = currentRoomData.defaultDialogue;
    }

    private void CheckRoomEncounter()
    {
        // 게임 오버 상태에서는 검사하지 않음
        if (battleManager.isGameOver)
        {
            return;
        }

        // DeepForest에서만 랜덤 인카운터 검사
        if(currentRoom != RoomType.DeepForest)
        {
            return;
        }

        lastEncounterRoom = currentRoom;
        hasEncounterRoom = true;

        EncounterManager.EncounterType encounter = encounterManager.CheckEncounter();

        if(encounter != EncounterManager.EncounterType.None)
        {
            leftButton.SetActive(false);
            frontButton.SetActive(false);
            rightButton.SetActive(false);
            backButton.SetActive(false);

            HandleEncounter(encounter);
        }
    }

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
        CabinEntrance
    }

    private RoomType currentRoom = RoomType.ForestPath;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowRoom();
    }

    public void MoveForward()
    {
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

            case RoomType.ForestLeft:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.OldCabin:
                TryMoveByChoice("앞으로");
                return;

            case RoomType.ForestDoor:
                currentRoom = RoomType.ForestDoor;
                break;

            case RoomType.FoggyForest:
                TryMoveByChoice("앞으로");
                return;

            default:
                return;
        }

        ShowRoom();

        // 장소 = "깊은 숲"이라면
        if(currentRoom == RoomType.DeepForest)
        {
            // 랜덤 이벤트 결과 저장
            EncounterManager.EncounterType result =
                encounterManager.CheckEncounter();

            // 이벤트 발생 여부 확인 (None이 아니면 실행)
            if (result != EncounterManager.EncounterType.None)
            {
                HandleEncounter(result);
            }
        }
    }

    private bool TryMoveByChoice(string choiceText)
    {
        // 현재 장소의 선택지 데이터 확인
        RoomData targetRoom = GetTargetRoom(choiceText);

        if(targetRoom == null)
        {
            Debug.LogWarning(
                "이동할 장소가 없습니다: " + choiceText
            );
            return false;
        }

        // RoomData의 ID를 기존 RoomType으로 변환
        RoomType targetType;

        if(!System.Enum.TryParse(
            targetRoom.roomID, true, out targetType)
            || !System.Enum.IsDefined(typeof(RoomType), targetType))
        {
            Debug.LogWarning(
                "RoomType 변환 실패: " + targetRoom.roomID
            );
            return false;
        }

        RoomType previousRoom = currentRoom;

        // 목적지 설정
        currentRoom = targetType;
        currentRoomData = targetRoom;

        // 다른 장소로 이동했다면 인카운터 검사 기록 초기화
        if(previousRoom != currentRoom)
        {
            hasEncounterRoom = false;
        }

        // 배경, 대사 및 장소 이벤트 갱신
        ShowRoom();

        // 새로운 장소 진입 시 인카운터 검사
        if(previousRoom != currentRoom)
        {
            CheckRoomEncounter();
        }
        return true;
    }

    public void MoveBack()
    {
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
                TryMoveByChoice("뒤로가기");
                return;

            case RoomType.DeepForest:
                if(inventoryManager.RemoveItem("귀환의 부적"))
                {
                    // 귀환 부적 사용 : 갈림길로 즉시 이동
                    currentRoom = RoomType.ForestCrossroad;

                    Debug.Log("귀환의 부적을 사용했다.");
                }
                else
                {
                    // 부적이 없을 경우 일반 경로로 복귀
                    currentRoom = RoomType.FoggyForest;

                    Debug.Log("일반 경로로 돌아갑니다.");
                }
                ShowRoom();
                return;

            default:
                return;
        }
    }

    public void MoveLeft()
    {
        // 게임 오버 상태라면 정지
        if (battleManager.isGameOver)
        {
            return;
        }

        if (currentRoom != RoomType.ForestCrossroad)
        {
            return;
        }

        TryMoveByChoice("왼쪽");
    }

    public void MoveRight()
    {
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
        // 깊은 숲에서 전투가 끝났을 때
        if (currentRoom == RoomType.DeepForest)
        {
            backButton.SetActive(true);
        }
    }

    private void ShowRoom()
    {
        // 현재 RoomType에 맞는 RoomData 검색
        RoomData foundData = FindRoomData(currentRoom);

        if(foundData != null)
        {
            currentRoomData = foundData;
            ApplyRoomBackground(currentRoomData);
        }
        else
        {
            Debug.LogWarning(
                "현재 장소의 RoomData를 찾지 못했습니다: " + currentRoom
            );
        }

        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        doorButton.SetActive(false);
        backButton.SetActive(false);

        switch (currentRoom)
        {
            case RoomType.ForestPath:
                currentRoomData = forestPathData;
                ApplyRoomBackground(forestPathData);

                // 대사 출력
                ShowDefaultDialogue();
                // 선택지 보여주기
                ShowChoicesFromData();

                backButton.SetActive(false);
                break;

            case RoomType.ForestCrossroad:
                currentRoomData = forestCrossroadData;

                if(cabinClueFound && !crossroadClueEventCompleted)
                {
                    PlayCrossroadClueEvent();
                }
                else
                {
                    // RoomData에 따라 방향 버튼 표시
                    ShowChoicesFromData();

                    if (forestDoorOpened)
                    {
                        dialogueText.text =
                            "* 다시 갈림길에 도착했다. \n" +
                            "* 어딘가에서 문이 열리는 소리가 들렸다.";
                    }
                    else if (foggyStoryCompleted)
                    {
                        dialogueText.text =
                            "* 익숙한 갈림길이다. \n" +
                            "* 아직 확인하지 못한 길이 남아 있다.";
                    }
                    else
                    {
                        // 일반적인 갈림길 대사
                        ShowDefaultDialogue();
                    }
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
                ShowChoicesFromData();
                break;

            case RoomType.OldCabin:
                dialogueText.text = "* 낡은 오두막을 발견했다.";
                ShowChoicesFromData();
                break;

            case RoomType.FoggyForest:
                // 스토리가 시작되기 전에는 이동 버튼 숨기기
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);
                backButton.SetActive(false);

                if (!foggyStoryCompleted)
                {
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
                    ShowDefaultDialogue();

                    // RoomData에 등록된 이동 버튼 표시
                    ShowChoicesFromData();
                }
                break;

            case RoomType.ForestDoor:
                if (forestDoorOpened)
                {
                    dialogueText.text = "* 문은 이미 열려 있다.";
                }
                else
                {
                    ShowDefaultDialogue();
                    ShowChoicesFromData();
                }
                ShowChoicesFromData();
                doorButton.SetActive(!forestDoorOpened);
                break;

            case RoomType.CabinEntrance:
                dialogueText.text = "* 오두막 입구 앞에 섰다.";

                ShowChoicesFromData();
                break;
        }

        // 오두막 입구에서만 조사 버튼 표시
        inspectButton.SetActive(
            currentRoom == RoomType.CabinEntrance
        );
    }

    void HandleEncounter(EncounterManager.EncounterType type)
    {
        backButton.SetActive(false);
        switch (type)
        {
            case EncounterManager.EncounterType.Item:

                // 소지품에 해당 아이템이 없다면,
                if (!inventoryManager.HasItem("낡은 단검"))
                {
                    inventoryManager.AddItem("낡은 단검");

                    dialogueManager.StartDialogue(new string[]
                        {
                            "* 나무 아래에서 작은 상자를 발견했다.",
                            "* 상자 안에는 낡은 단검이 들어 있었다.",
                            "유나: 이건 나중에 쓸 수 있을 것 같아.",
                            "* 낡은 단검을 획득했다."
                        },
                        () =>
                        {
                            // 대화가 끝나면 뒤로가기 버튼 표시
                            backButton.SetActive(true);
                        }
                    );
                }
                else
                {
                    dialogueManager.StartDialogue(new string[]
                        {
                            "* 나무 아래 작은 상자를 발견했다.",
                            "* 하지만 상자 안은 아무것도 없었다."
                        },
                        () =>
                        {
                            // 이미 단검이 있어도 대화 종료 후 버튼 표시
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
                    backButton.SetActive(true);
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
                    "* 야생개 한 마리가 당신을 덮쳤다!"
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
        // 이미 문을 열었다면
        if (forestDoorOpened)
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "*문은 이미 열려 있다.",
                    "유나: 이제 안으로 들어갈 수 있겠어."
                }
            );
            return;
        }

        //낡은 단검이 없다면
        if(!inventoryManager.HasItem("낡은 단검"))
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 문은 굳게 잠겨 있다.",
                    "* 잠금장치에 무언가를 끼울 수 있을 것 같다.",
                    "유나: 열 수 있는 도구가 필요해."
                }
            );
            return;
        }

        // 오두막 단서를 발견하지 못했다면
        if (!cabinClueFound)
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 단검을 틈새로 끼워보았다.",
                    "* 하지만 문은 열리지 않았다.",
                    "유나: 단검만으로는 부족한 것 같아.",
                    "* 문 표면에 알 수 없는 문양이 새겨져 있다."
                }
            );
            return;
        }

        doorButton.SetActive(false);

        dialogueManager.StartDialogue(
            new string[]
            {
                "* 오두막에서 보았던 문양이 떠올랐다.",
                "유나: 이 문양... 분명 그 종이에 있었어.",
                "* 단검을 문양 아래의 틈에 끼웠다.",
                "* 끼이이익...",
                "* 닫혀 있었던 문이 천천히 열린다....",
                "유나: 드디어 열렸어..."
            },
            () =>
            {
                forestDoorOpened = true;

                Debug.Log("숲속의 문을 열었다.");
            }
        );
    }

    public void InspectCabin()
    {
        // 단서를 아직 발견하지 못한 경우
        if (!cabinClueFound)
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 오래된 오두막 앞에 도착했다.",
                    "유나: 이곳에는 누가 살았던 걸까...",
                    "* 문 옆에 낡은 종이 한 장이 끼워져 있다.",
                    "유나: 이 문양... 어디서 본 것 같은데..."
                },
                () =>
                {
                    cabinClueFound = true;

                    Debug.Log("오두막 단서 발견 완료!");
                }
            );
        }
        else
        {
            // 이미 조사한 경우
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 오두막 앞에는 여전히 적막이 흐른다.",
                    "유나: 여기는 이미 조사했어."
                }
            );
        }
    }

    private void PlayCrossroadClueEvent()
    {
        // 아직 단서를 발견하지 않았다면 실행하지 않음.
        if (!cabinClueFound || crossroadClueEventCompleted || crossroadClueEventPlaying)
        {
            return;
        }

        crossroadClueEventCompleted = true;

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
                crossroadClueEventCompleted = true;
                crossroadClueEventPlaying = false;

                // 현재 장소의 일반 UI 복구
                ShowRoom();

                Debug.Log("갈림길 단서 이벤트 완료");
            }
        );
    }
}
