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
    }

    public void MoveLeft()
    {
        if(currentRoom != RoomType.ForestCrossroad)
        {
            return;
        }

        currentRoom = RoomType.ForestLeft;
        ShowRoom();
    }

    public void MoveRight()
    {
        if(currentRoom != RoomType.ForestCrossroad)
        {
            return;
        }

        currentRoom = RoomType.OldCabin;
        ShowRoom();
    }

    void ShowRoom()
    {
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);

        switch (currentRoom)
        {
            case RoomType.ForestPath:
                backgroundImage.sprite = forestPath;
                dialogueText.text = "* 당신은 숲길에 서 있습니다.";
                frontButton.SetActive(true);
                break;

            case RoomType.ForestCrossroad:
                backgroundImage.sprite = forestCrossroad;
                dialogueText.text = "* 길이 갈라져 있다. 어디로 가야하지....";
                leftButton.SetActive(true);
                frontButton.SetActive(true);
                rightButton.SetActive(true);
                break;

            case RoomType.ForestLeft:
                backgroundImage.sprite = forestLeft;
                dialogueText.text = "* 왼쪽 숲길에 들어섰다.";
                frontButton.SetActive(true);
                break;

            case RoomType.DeepForest:
                backgroundImage.sprite = deepForest;
                dialogueText.text = "* 숲이 깊어진다.";
                frontButton.SetActive(false); // 아직 다음 장소를 정하지 못함.
                break;

            case RoomType.OldCabin:
                backgroundImage.sprite = oldCabin;
                dialogueText.text = "* 낡은 오두막을 발견했다.";
                frontButton.SetActive(true);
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
                            // 모든 대사가 끝나면 앞으로 버튼 표시
                            frontButton.SetActive(true);
                        }
                    );
                }
                break;

            case RoomType.ForestDoor:
                backgroundImage.sprite = forestDoor;
                dialogueText.text = "* 숲 한가운데 낯선 문이 서 있다.";
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);
                break;

            case RoomType.CabinEntrance:
                backgroundImage.sprite = oldCabin;
                dialogueText.text = "* 오두막 입구 앞에 섰다.";
                break;
        }
    }
}
