using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoomManager : MonoBehaviour
{
    public Image backgroundImage;
    public TMP_Text dialogueText;

    public Sprite forestPath;
    public Sprite forestCrossroad;
    public Sprite forestLeft;
    public Sprite deepForest;
    public Sprite foggyForest;
    public Sprite oldCabin;
    public Sprite forestDoor;

    public GameObject leftButton;
    public GameObject frontButton;
    public GameObject rightButton;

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
                currentRoom = RoomType.DeepForest;
                break;

            case RoomType.ForestLeft:
                currentRoom = RoomType.ForestLeft;
                break;

            case RoomType.OldCabin:
                currentRoom = RoomType.CabinEntrance;
                break;

            case RoomType.ForestDoor:
                currentRoom = RoomType.ForestDoor;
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
                frontButton.SetActive(true);
                break;

            case RoomType.OldCabin:
                backgroundImage.sprite = oldCabin;
                dialogueText.text = "* 낡은 오두막을 발견했다.";
                frontButton.SetActive(true);
                break;

            case RoomType.FoggyForest:
                backgroundImage.sprite = foggyForest;
                dialogueText.text = "* 안개가 짙어진다.";
                frontButton.SetActive(true);
                break;

            case RoomType.ForestDoor:
                backgroundImage.sprite = forestDoor;
                dialogueText.text = "* 숲 한가운데 낯선 문이 서 있다.";
                leftButton.SetActive(false);
                frontButton.SetActive(false);
                rightButton.SetActive(false);
                break;
        }
    }
}
