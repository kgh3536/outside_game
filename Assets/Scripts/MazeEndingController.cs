using System;
using TMPro;
using UnityEngine;

/// <summary>
/// 미궁 보스 등장, 승리 후 대사, 출구 개방, 요정 엔딩의 연출을 담당한다.
/// 저장 데이터에 영향을 주는 상태 플래그와 장소 이동은 기존 RoomManager가 소유한다.
/// </summary>
public sealed class MazeEndingController : MonoBehaviour
{
    private static string[] UseDialogue(string[] configured, string[] fallback)
    {
        return configured != null && configured.Length > 0 ? configured : fallback;
    }

    private static void HideDirections(GameObject left, GameObject front, GameObject right, GameObject back)
    {
        if (left != null) left.SetActive(false);
        if (front != null) front.SetActive(false);
        if (right != null) right.SetActive(false);
        if (back != null) back.SetActive(false);
    }

    public bool PlayBossIntroduction(DialogueManager dialogue, BattleManager battle,
        OutsideProgressionData data, GameObject left, GameObject front, GameObject right, GameObject back)
    {
        if (dialogue == null || battle == null)
        {
            Debug.LogError("보스 이벤트에 필요한 매니저가 없습니다.");
            return false;
        }
        HideDirections(left, front, right, back);
        dialogue.StartDialogue(UseDialogue(data != null ? data.bossIntroductionDialogues : null,
            FALLBACK0), () => battle.StartBattle());
        return true;
    }

    public void PlayBossVictory(DialogueManager dialogue, OutsideProgressionData data,
        GameObject front, Action onDialogueComplete)
    {
        if (front != null) front.SetActive(false);
        if (dialogue == null) { onDialogueComplete?.Invoke(); return; }
        dialogue.StartDialogue(UseDialogue(data != null ? data.bossVictoryDialogues : null,
            FALLBACK1), onDialogueComplete);
    }

    public void PlayDoorOpening(DialogueManager dialogue, OutsideProgressionData data,
        GameObject front, Action onDoorOpened)
    {
        if (front != null) front.SetActive(false);
        if (dialogue == null) { onDoorOpened?.Invoke(); return; }
        dialogue.StartDialogue(UseDialogue(data != null ? data.mazeDoorOpeningDialogues : null,
            FALLBACK2), onDoorOpened);
    }

    public void PlayDoorPassage(DialogueManager dialogue, OutsideProgressionData data,
        GameObject left, GameObject front, GameObject right, GameObject back, Action onComplete)
    {
        HideDirections(left, front, right, back);
        if (dialogue == null) { onComplete?.Invoke(); return; }
        dialogue.StartDialogue(UseDialogue(data != null ? data.mazeDoorPassageDialogues : null,
            FALLBACK3), onComplete);
    }

    public void PlayFairyEnding(DialogueManager dialogue, OutsideProgressionData data,
        GameObject left, GameObject front, GameObject right, GameObject back, TMP_Text text, System.Action onEndingComplete = null)
    {
        HideDirections(left, front, right, back);
        if (dialogue == null) return;
        dialogue.StartDialogue(UseDialogue(data != null ? data.fairyEndingDialogues : null,
            FALLBACK4), () =>
            {
                if (text != null) text.text = "OUTSIDE\nTo Be Continued";

                StartCoroutine(ReturnToTitleAfterDelay(onEndingComplete));
            });
    }

    private System.Collections.IEnumerator ReturnToTitleAfterDelay(
    System.Action onEndingComplete)
    {
        // 엔딩 문구 3초간 표시
        yield return new WaitForSecondsRealtime(3f);

        // RoomManager에서 전달한 타이틀 이동 함수 실행
        onEndingComplete?.Invoke();
    }

    private static readonly string[] FALLBACK0 = new string[]
            {
                "* 미궁의 끝에 거대한 철문이 나타났다.",
                "유나: 저기가... 출구인가?",
                "* 하지만 철문 앞에는 거대한 형체가 서 있었다.",
                "* 그것은 마치 누군가의 접근을 기다리고 있었던 것처럼 움직이지 않았다.",
                "유나: 당신이 이 미궁의 수호자야...?",
                "* 수호자가 천천히 유나를 향해 돌아섰다.",
                "* 미궁의 최종 보스가 나타났다!"
            };

    private static readonly string[] FALLBACK1 = new string[]
            {
            "* 미궁의 수호자가 마침내 무너졌다.",
            "유나: \"하아... 드디어 쓰러뜨렸어.\"",
            "* 미궁을 뒤덮었던 불길한 기운이 사라졌다.",
            "* 유나는 숨을 고른 뒤 거대한 철문 앞으로 다가갔다.",
            "유나: \"이 문을 열면... 정말 밖으로 나갈 수 있는 걸까?\""
            };

    private static readonly string[] FALLBACK2 = new string[]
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
            };

    private static readonly string[] FALLBACK3 = new string[]
            {
                "* 유나는 조심스럽게 열린 철문을 통과했다.",
                "* 차가운 바람이 얼굴을 스쳐 지나간다.",
                "유나: \"여긴... 어디지?\"",
                "* 주변은 짙은 안개로 뒤덮여 있다.",
                "* 그 순간, 안개 너머에서 작은 빛이 반짝였다.",
                "유나: \"...누구 있어?\""
            };

    private static readonly string[] FALLBACK4 = new string[]
            {
                "* 안개 너머에서 작은 빛이 모습을 드러냈다.",
                "* 빛 속에는 날개를 가진 요정의 실루엣이 보였다.",
                "유나: \"당신은... 누구세요?\"",
                "요정: \"...이정도면 훌륭한데..?\"",
                "요정: \"....앞날이 어떻게 될진 모르겠지만, 만족해.\"",
                "요정: \"좋아, 이방인. 따라오라고.\""
            };

}
