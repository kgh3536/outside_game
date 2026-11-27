using UnityEngine;
using System;
using Random = UnityEngine.Random;

/// <summary>
/// 미궁의 휴식 공간 및 보물상자 등장 규칙을 담당합니다.
/// 이미지/대사/보상 및 기존 진행 상태는 현재 RoomManager가 유지하며,
/// 단계적으로 역할을 분리하기 위한 첫 번째 안전한 전환 단계입니다.
/// </summary>
public class MazeEventManager : MonoBehaviour
{
    // 기존 RoomManager의 임계값(휴식: 5턴 후, 재등장 8턴 제한)을 그대로 유지
    public bool CanStartRest(bool inMaze, bool eventActive, int moveCount,
        int lastRestMove, float chance, bool hasBackground)
    {
        if (!inMaze || eventActive || moveCount < 5 || !hasBackground)
            return false;

        if (moveCount - lastRestMove <= 8)
            return false;

        return Random.value < Mathf.Clamp01(chance);
    }

    // 기존 RoomManager의 임계값(보물: 3턴 후, 재등장 6턴 제한)을 그대로 유지
    public bool CanStartTreasure(bool inMaze, bool eventActive, int moveCount,
        int lastTreasureMove, float chance, bool dependenciesReady)
    {
        if (!inMaze || eventActive || moveCount < 3 || !dependenciesReady)
            return false;

        if (moveCount - lastTreasureMove <= 6)
            return false;

        return Random.value < Mathf.Clamp01(chance);
    }
    // 미궁 휴식 대사 및 HP 회복 처리. 화면 전환은 RoomManager가 담당합니다.
    public void PlayRestEvent(DialogueManager dialogue, PlayerStatus player,
        int healAmount, Func<bool> isEventStillActive, Action<int> completed)
    {
        if (dialogue == null || player == null)
            return;

        dialogue.StartDialogue(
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
                if (isEventStillActive != null && !isEventStillActive())
                    return;

                int beforeHP = player.currentHP;
                player.Heal(healAmount);
                completed?.Invoke(player.currentHP - beforeHP);
            });
    }

    // 미궁 보물상자 대사 및 보상 처리. 기존과 동일하게 물약 2개를 지급합니다.
    public void PlayTreasureEvent(DialogueManager dialogue, InventoryManager inventory,
        string itemName, Func<bool> isEventStillActive, Action completed)
    {
        if (dialogue == null || inventory == null)
            return;

        dialogue.StartDialogue(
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
                if (isEventStillActive != null && !isEventStillActive())
                    return;

                inventory.AddItem(itemName);
                inventory.AddItem(itemName);
                completed?.Invoke();
            });
    }

}
