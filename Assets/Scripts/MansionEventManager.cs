using System;
using UnityEngine;

/// <summary>
/// 저택의 상호작용 대사/보상/문 개방을 담당한다.
/// 저장과 UI 상태 플래그는 기존 RoomManager가 소유하여 SaveDto 호환성을 보존한다.
/// </summary>
public sealed class MansionEventManager : MonoBehaviour
{
    public void TryOpenGeneratorDoor(
        DialogueManager dialogue, InventoryManager inventory,
        GameObject left, GameObject front, GameObject right, GameObject back,
        GameObject houseInspect, GameObject inspect, GameObject door,
        Action onBegin, Action onOpened)
    {
        if (dialogue == null || inventory == null) return;
        if (!inventory.HasItem("발전기실 열쇠"))
        {
            dialogue.StartDialogue(new string[]
            {
                "* 문이 굳게 잠겨 있다.",
                "유나: \"열쇠가 필요할 것 같아.\""
            });
            return;
        }

        onBegin?.Invoke();
        if (left != null) left.SetActive(false);
        if (front != null) front.SetActive(false);
        if (right != null) right.SetActive(false);
        if (back != null) back.SetActive(false);
        if (houseInspect != null) houseInspect.SetActive(false);
        if (inspect != null) inspect.SetActive(false);
        if (door != null) door.SetActive(false);

        dialogue.StartDialogue(new string[]
        {
            "* 유나는 발전기실 열쇠를 꺼냈다.",
            "* 철컥!",
            "* 잠겨 있던 문이 열렸다.",
            "유나: \"아래로 내려가는 계단이 있네...\""
        }, () =>
        {
            inventory.RemoveItem("발전기실 열쇠");
            onOpened?.Invoke();
        });
    }

    public void InspectLivingRoomFuse(
        DialogueManager dialogue, InventoryManager inventory, Action onDone)
    {
        if (dialogue == null || inventory == null) return;
        dialogue.StartDialogue(new string[]
        {
            "* 유나는 거실의 테이블을 살펴보았다.",
            "* 테이블 아래에서 작은 서랍을 발견했다.",
            "유나: \"뭔가 들어 있는데...?\"",
            "* 서랍 안에는 예비 퓨즈가 들어 있었다.",
            "유나: \"발전기를 수리할 때 필요하겠어.\"",
            "* 예비 퓨즈를 획득했다."
        }, () =>
        {
            if (!inventory.HasItem("예비 퓨즈"))
                inventory.AddItem("예비 퓨즈");
            onDone?.Invoke();
        });
    }

    public void InspectBathroomCabinet(
        DialogueManager dialogue, InventoryManager inventory,
        string itemName, Action onDone)
    {
        if (dialogue == null || inventory == null) return;
        dialogue.StartDialogue(new string[]
        {
            "* 유나는 세면대 아래의 수납장을 열었다.",
            "* 안쪽에는 오래된 수건과 작은 약병이 있었다.",
            "유나: \"이건 아직 사용할 수 있겠어.\"",
            "* 회복 물약을 획득했다."
        }, () =>
        {
            inventory.AddItem(itemName);
            onDone?.Invoke();
        });
    }

    public void InspectGenerator(
        DialogueManager dialogue, InventoryManager inventory,
        bool alreadyPowered, Action<bool> onDone)
    {
        if (dialogue == null || inventory == null) return;
        if (alreadyPowered)
        {
            dialogue.StartDialogue(new string[]
            {
                "* 발전기가 정상적으로 작동하고 있다.",
                "유나: \"이제 다른 곳을 확인해 보자.\""
            }, () => onDone?.Invoke(false));
            return;
        }

        if (!inventory.HasItem("예비 퓨즈"))
        {
            dialogue.StartDialogue(new string[]
            {
                "* 오래된 발전기가 멈춰 있다.",
                "* 내부의 퓨즈가 손상된 것 같다.",
                "유나: \"교체할 퓨즈가 필요하겠어.\""
            }, () => onDone?.Invoke(false));
            return;
        }

        dialogue.StartDialogue(new string[]
        {
            "* 유나는 발전기의 덮개를 열었다.",
            "* 손상된 퓨즈를 발견했다.",
            "유나: \"이걸 교체하면 되겠어.\"",
            "* 예비 퓨즈를 끼워 넣었다.",
            "* 발전기의 스위치를 올렸다.",
            "* ...",
            "* 발전기가 다시 작동하기 시작했다!",
            "유나: \"됐다! 전기가 돌아왔어!\""
        }, () =>
        {
            bool repaired = inventory.RemoveItem("예비 퓨즈");
            onDone?.Invoke(repaired);
        });
    }
    /// <summary>
    /// 거실의 가족사진 조사 대사를 담당한다.
    /// 조사 완료 상태와 버튼 복원은 기존 RoomManager가 관리한다.
    /// </summary>
    public void InspectFamilyPhoto(DialogueManager dialogue, Action onDone)
    {
        if (dialogue == null) return;

        dialogue.StartDialogue(new string[]
        {
            "* 거실 구석에 낡은 사진이 놓여 있다.",
            "유나: ... 이건 뭐지?",
            "* 유나는 먼지가 쌓인 액자를 들어 올렸다.",
            "* 사진 안에는 어떤 가족사진이 있었다.",
            "* 유나가 모르는 사람이었다.",
            "유나: 누구지...?",
            "유나: 더 찾아봐야겠어."
        }, () => onDone?.Invoke());
    }

}
