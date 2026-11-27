using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// RoomManager에서 화면 출력 책임만 위임받습니다.
/// 전투, 스토리 상태, 저장 상태는 변경하지 않습니다.
/// </summary>
public class RoomViewController : MonoBehaviour
{
    public void ApplyRoomBackground(
        RoomData roomData, Image backgroundImage,
        bool powerRestored, bool isHallway, bool generatorDoorOpened,
        Sprite hallwayOpenedBackground, Sprite hallwayBrightOpenedBackground)
    {
        if (roomData == null)
        {
            Debug.LogWarning("RoomData가 연결되지 않았습니다.");
            return;
        }
        if (roomData.background == null)
        {
            Debug.LogWarning(roomData.roomID + "의 배경 이미지가 없습니다.");
            return;
        }
        Sprite selectedBackground = roomData.background;
        if (powerRestored && roomData.poweredBackground != null)
            selectedBackground = roomData.poweredBackground;
        if (isHallway && generatorDoorOpened)
        {
            if (powerRestored)
            {
                if (hallwayBrightOpenedBackground != null)
                    selectedBackground = hallwayBrightOpenedBackground;
            }
            else if (hallwayOpenedBackground != null)
            {
                selectedBackground = hallwayOpenedBackground;
            }
        }
        backgroundImage.sprite = selectedBackground;
    }

    public void ShowChoicesFromData(RoomData currentRoomData,
        GameObject leftButton, GameObject frontButton,
        GameObject rightButton, GameObject backButton)
    {
        if (currentRoomData == null)
        {
            Debug.LogWarning("현재 RoomData가 없습니다.");
            return;
        }
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        backButton.SetActive(false);
        if (currentRoomData.choices == null)
            return;
        foreach (RoomChoice choice in currentRoomData.choices)
        {
            if (choice == null || choice.targetRoom == null)
                continue;
            switch (choice.choiceText)
            {
                case "왼쪽": leftButton.SetActive(true); break;
                case "앞으로": frontButton.SetActive(true); break;
                case "오른쪽": rightButton.SetActive(true); break;
                case "뒤로가기": backButton.SetActive(true); break;
            }
        }
    }

    public void ShowDefaultDialogue(RoomData currentRoomData, TMP_Text dialogueText,
        bool isGeneratorRoom, bool powerRestored)
    {
        if (currentRoomData == null)
        {
            Debug.LogWarning("현재 RoomData가 없습니다.");
            return;
        }
        if (isGeneratorRoom && powerRestored)
        {
            dialogueText.text =
                "* 발전기가 일정한 소음을 내며 작동하고 있다.\n" +
                "* 천장의 조명이 밝게 켜져 있다.";
            return;
        }
        dialogueText.text = currentRoomData.defaultDialogue;
    }

    public void PrepareRoomView(
        RoomManager.RoomType currentRoom,
        GameObject leftButton, GameObject frontButton,
        GameObject rightButton, GameObject doorButton, GameObject backButton,
        GameObject houseInspectButton, GameObject yunaImage,
        TMP_Text dialogueText, Color originalDialogueColor,
        RoomUILayoutController uiLayout)
    {
        leftButton.SetActive(false);
        frontButton.SetActive(false);
        rightButton.SetActive(false);
        doorButton.SetActive(false);
        backButton.SetActive(false);
        if (houseInspectButton != null)
            houseInspectButton.SetActive(false);

        bool isMansion =
            currentRoom == RoomManager.RoomType.BeyondDoor ||
            currentRoom == RoomManager.RoomType.MansionStudy ||
            currentRoom == RoomManager.RoomType.MansionBasementEntrance ||
            currentRoom == RoomManager.RoomType.UpstairsLanding ||
            currentRoom == RoomManager.RoomType.MansionHallway ||
            currentRoom == RoomManager.RoomType.MansionBathroom ||
            currentRoom == RoomManager.RoomType.MansionGeneratorRoom ||
            currentRoom == RoomManager.RoomType.MansionExitDoor;

        if (yunaImage != null)
        {
            yunaImage.SetActive(!isMansion);
            Debug.Log("현재 장소: " + currentRoom +
                " / 저택 여부: " + isMansion +
                " / 유나 이미지 활성화: " + yunaImage.activeSelf);
        }
        else
        {
            Debug.LogWarning("Yuna Image가 Inspector에 연결되지 않았습니다.");
        }

        if (dialogueText != null)
            dialogueText.color = isMansion ? Color.white : originalDialogueColor;

        if (uiLayout != null)
        {
            uiLayout.ApplyLayout(isMansion);
            uiLayout.ResetBackButtonLabel();
            if (currentRoom == RoomManager.RoomType.BeyondDoor)
                uiLayout.ApplyLivingRoomLayout();
            else if (currentRoom == RoomManager.RoomType.MansionStudy)
                uiLayout.ApplyStudyLayout();
            else if (currentRoom == RoomManager.RoomType.MansionBathroom)
                uiLayout.ApplyBathroomLayout();
            else if (currentRoom == RoomManager.RoomType.MansionHallway)
                uiLayout.ApplyHallwayLayout();
            else if (currentRoom == RoomManager.RoomType.UpstairsLanding)
                uiLayout.ApplyUpstairsLandingLayout();
        }
    }
}
