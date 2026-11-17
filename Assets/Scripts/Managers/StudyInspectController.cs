using UnityEngine;
using UnityEngine.UI;

public class StudyInspectController : MonoBehaviour
{
    // 기존 시스템
    public DialogueManager dialogueManager;
    public InventoryManager inventoryManager;

    private Button inspectButton;
    private bool isInspecting = false;

    private const string KEY_ITEM = "발전기실 열쇠";

    private void Awake()
    {
        inspectButton = GetComponent<Button>();
    }

    public void InspectStudy()
    {
        // 이미 조사 대사가 진행 중이라면 중복 실행 방지
        if (isInspecting)
        {
            return;
        }

        if(dialogueManager == null || inventoryManager == null)
        {
            Debug.LogWarning("서재 조사 시스템 참조가 연결되지 않았습니다.");
            return;
        }

        isInspecting = true;

        if (inspectButton != null)
        {
            inspectButton.interactable = false;
        }

        // 이미 열쇠를 획득했다면 재조사 대사만 출력
        if (inventoryManager.HasItem(KEY_ITEM))
        {
            dialogueManager.StartDialogue(
                new string[] 
                {
                    "* 서랍 안은 이미 비어 있다.",
                    "유나: 이곳에서 필요한 건 찾은 것 같아."
                },
                FinishInspect
            );

            return;
        }

        // 최초 조사
        dialogueManager.StartDialogue(
            new string[]
            {
                "* 유나는 먼지가 쌓인 책상을 살펴보았다.",
                "* 책상 위에는 낡은 일기장이 놓여 있다.",
                "유나: 누군가 여기서 생활했던 흔적이 있어...",

                "* 유나는 창가의 빛을 이용해 일기장의 첫 장을 읽어보았다.",
                "\"이번에는 제대로된 인물을 골랐다...\"",
                "\"위험은 있겠지만....\"",
                "\"부디 그녀가 활약을 제대로 해주었으면 좋겠는 바이다.\"",
                "유나: ...이게 무슨 소리야?",
                "* 일기장 뒷면에는 이렇게 적혀있었다.",
                "\"발전기는 1층 오른쪽. 열쇠는 서랍구석에 있다. 잘 찾으라고. 이방인.\"",
                "유나: ... 이 사람, 내가 여기 있다는 걸 아는 건가?",

                "* 유나는 서랍을 뒤져보았다.",
                "* 서랍 안에서 작은 금속 열쇠를 발견했다.",
                "* 발전기실 열쇠를 획득했다."
            },
            () =>
            {
                // 대사가 완전히 끝난 후 아이템 지급
                if (!inventoryManager.HasItem(KEY_ITEM))
                {
                    inventoryManager.AddItem(KEY_ITEM);
                }

                FinishInspect();
            }
        );
    }

    private void FinishInspect()
    {
        isInspecting = false;

        if(inspectButton != null)
        {
            inspectButton.interactable = true;
        }
    }
}
