using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class RoomManager : MonoBehaviour
{
    public Image backgroundImage;

    public Sprite forestPath;
    public Sprite forestCrossroad;

    public TMP_Text dialogueText;

    public GameObject leftButton;
    public GameObject frontButton;
    public GameObject rightButton;

    private int currentRoom = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ShowRoom();
    }

    public void MoveForward()
    {
        currentRoom++;
        ShowRoom();
    }

    void ShowRoom()
    {
        if (currentRoom == 0)
        {
            backgroundImage.sprite = forestPath;

            dialogueText.text = "* 당신은 숲길에 서 있습니다.";

            leftButton.SetActive(false);
            frontButton.SetActive(true);
            rightButton.SetActive(false);
        }

        // 갈림길
        else if (currentRoom == 1)
        {
            backgroundImage.sprite = forestCrossroad;
            dialogueText.text = "* 길이 여러 방향으로 갈라져 있다.";


            leftButton.SetActive(true);
            frontButton.SetActive(true);
            rightButton.SetActive(true);
        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
