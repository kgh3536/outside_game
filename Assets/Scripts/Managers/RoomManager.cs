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


    // 배경 스프라이트
    public Sprite forestPath;
    public Sprite forestCrossroad;
    public Sprite forestLeft;
    public Sprite deepForest;
    public Sprite foggyForest;
    public Sprite oldCabin;
    public Sprite forestDoor;

    // 선택 버튼
    public GameObject leftButton;
    public GameObject frontButton;
    public GameObject rightButton;
    public GameObject doorButton;
    public GameObject backButton;

    private bool forestDoorOpened = false;

    // 깊은 숲에 들어갈 때마다 부적을 무한히 지급하지 않도록 하기 위함임.
    private bool returnCharmGiven = false;

    // 대사 중복 방지
    private bool foggyStoryCompleted = false;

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
                currentRoom = RoomType.ForestCrossroad;
                break;

            case RoomType.ForestCrossroad:
                currentRoom = RoomType.FoggyForest;
                break;

            case RoomType.ForestLeft:
                currentRoom = RoomType.ForestDoor;
                break;

            case RoomType.OldCabin:
                currentRoom = RoomType.CabinEntrance;
                break;

            case RoomType.ForestDoor:
                currentRoom = RoomType.ForestDoor;
                break;

            case RoomType.FoggyForest:
                currentRoom = RoomType.DeepForest;
                break;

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
                currentRoom = RoomType.ForestCrossroad;
                break;

            case RoomType.FoggyForest:
                currentRoom = RoomType.ForestCrossroad;
                break;

            case RoomType.OldCabin:
                currentRoom = RoomType.ForestCrossroad;
                break;

            case RoomType.ForestDoor:
                currentRoom = RoomType.ForestLeft;
                break;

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
                break;

            case RoomType.CabinEntrance:
                currentRoom = RoomType.OldCabin;
                break;

            default:
                return;
        }

        ShowRoom();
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

        currentRoom = RoomType.ForestLeft;
        ShowRoom();
    }

    public void MoveRight()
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

        currentRoom = RoomType.OldCabin;
        ShowRoom();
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

    void ShowRoom()
    {
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        doorButton.SetActive(false);
        backButton.SetActive(false);

        switch (currentRoom)
        {
            case RoomType.ForestPath:
                backgroundImage.sprite = forestPath;
                dialogueText.text = "* 당신은 숲길에 서 있습니다.";
                frontButton.SetActive(true);

                backButton.SetActive(false);
                break;

            case RoomType.ForestCrossroad:
                backgroundImage.sprite = forestCrossroad;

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
                    dialogueText.text =
                        "* 길이 갈라져 있다. 어디로 가야 할까...";

                }
                leftButton.SetActive(true);
                frontButton.SetActive(true);
                rightButton.SetActive(true);
                break;

            case RoomType.ForestLeft:
                backgroundImage.sprite = forestLeft;
                dialogueText.text = "* 왼쪽 숲길에 들어섰다.";
                frontButton.SetActive(true);

                backButton.SetActive(true);
                break;

            case RoomType.DeepForest:
                backgroundImage.sprite = deepForest;
                dialogueText.text = "* 숲이 깊어진다.";
                frontButton.SetActive(false); // 아직 다음 장소를 정하지 못함.

                if (!returnCharmGiven)
                {
                    inventoryManager.AddItem("귀환의 부적");
                    returnCharmGiven = true;
                }

                backButton.SetActive(true);
                break;

            case RoomType.OldCabin:
                backgroundImage.sprite = oldCabin;
                dialogueText.text = "* 낡은 오두막을 발견했다.";
                frontButton.SetActive(true);

                backButton.SetActive(true);
                break;

            case RoomType.FoggyForest:
                backgroundImage.sprite = foggyForest;
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);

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
                            foggyStoryCompleted = true;
                            // 모든 대사가 끝나면 앞으로 버튼 표시
                            frontButton.SetActive(true);
                            // 대화 종료 후 활성화
                            backButton.SetActive(true);
                        }
                    );
                }
                else
                {
                    dialogueText.text = " * 여전히 짙은 안개가 숲을 뒤덮고 있다.";
                    frontButton.SetActive(true);
                    backButton.SetActive(true);
                }
                break;

            case RoomType.ForestDoor:
                backgroundImage.sprite = forestDoor;
                dialogueText.text = forestDoorOpened 
                    ? "* 문은 이미 열려 있다."
                    : "* 숲 한가운데 낯선 문이 서 있다.";
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);
                doorButton.SetActive(!forestDoorOpened);

                backButton.SetActive(true);
                break;

            case RoomType.CabinEntrance:
                backgroundImage.sprite = oldCabin;
                dialogueText.text = "* 오두막 입구 앞에 섰다.";

                backButton.SetActive(true);
                break;
        }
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
        if(currentRoom!= RoomType.ForestDoor)
        {
            return;
        }

        if (forestDoorOpened)
        {
            return;
        }

        doorButton.SetActive(false);

        // 낡은 단검을 가지고 있는지 확인
        if(inventoryManager.HasItem("낡은 단검"))
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 낯선 문을 자세히 살펴보았다.",
                    "* 문에 오래된 잠금장치가 달려 있다.",
                    "유나 : 이 단검으로 틈을 벌릴 수 있을까?",
                    "* 낡은 단검을 잠금장치에 끼워 넣었다.",
                    "* 찰칵!",
                    "* 잠금장치가 풀렸다.",
                    "* 유나: ...열렸어."
                },
                () =>
                {
                    forestDoorOpened = true;
                    dialogueText.text = "* 문이 열렸다.";
                    backButton.SetActive(true);
                }
            );
        }
        else
        {
            dialogueManager.StartDialogue(
                new string[]
                {
                    "* 낯선 문을 자세히 살펴보았다.",
                    "* 문은 단단히 잠겨 있다.",
                    "유나: 무언가 도구가 필요할 것 같아..."
                },
                () =>
                {
                    // 조사 후 다시 시도할 수 있도록 버튼을 복구
                    doorButton.SetActive(true);
                }
            );
        }
    }
}
