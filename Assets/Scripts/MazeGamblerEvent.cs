using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 미궁 도박꾼의 등장, 승부, 보상 적용 시점, 이미지 및 효과음을 담당한다.
/// 기존 RoomManager의 직렬화된 Inspector 참조는 유지해 마이그레이션 부담을 줄인다.
/// </summary>
[RequireComponent(typeof(RoomManager))]
public class MazeGamblerEvent : MonoBehaviour
{
    private RoomManager roomManager;

    public enum MazeGamblerPhase
    {
        None, Talking, FirstChoice, SecondChoice, ReadyToLeave
    }

    private MazeGamblerPhase mazeGamblerPhase = MazeGamblerPhase.None;
    private bool mazeGamblerAppeared;
    private bool yutResultPending;
    private bool pendingYutIsMo;
    private int pendingYutRound;
    private int pendingYutDamage;

    public bool IsActive => mazeGamblerPhase != MazeGamblerPhase.None;
    public bool HasAppeared => mazeGamblerAppeared;

    private void Awake()
    {
        roomManager = GetComponent<RoomManager>();
    }

    private void OnEnable()
    {
        if (roomManager == null) roomManager = GetComponent<RoomManager>();
        if (roomManager != null && roomManager.dialogueManager != null)
            roomManager.dialogueManager.OnLineShown += HandleYutDialogueLine;
    }

    private void OnDisable()
    {
        if (roomManager != null && roomManager.dialogueManager != null)
            roomManager.dialogueManager.OnLineShown -= HandleYutDialogueLine;
    }

    public void ResetForNewMaze()
    {
        mazeGamblerAppeared = false;
        ResetTransientState();
    }

    public void ResetTransientState()
    {
        mazeGamblerPhase = MazeGamblerPhase.None;
        yutResultPending = false;
        pendingYutRound = 0;
        pendingYutDamage = 0;
        HideYutResult();
    }

    public bool ContinueIfReady()
    {
        if (mazeGamblerPhase != MazeGamblerPhase.ReadyToLeave)
            return false;
        ResetTransientState();
        return true;
    }

    public void AcceptChoice()
    {
        if (mazeGamblerPhase == MazeGamblerPhase.FirstChoice)
            PlayMazeGamblerFirst();
        else if (mazeGamblerPhase == MazeGamblerPhase.SecondChoice)
            PlayMazeGamblerSecond();
    }

    public void DeclineChoice()
    {
        if (mazeGamblerPhase == MazeGamblerPhase.FirstChoice)
            DeclineMazeGambler();
        else if (mazeGamblerPhase == MazeGamblerPhase.SecondChoice)
            StartMazeGamblerFarewell();
    }

    public bool TryStartMazeGambler()
    {
        // 일반 미궁 탐험 중에만 등장
        if (!roomManager.IsMazeExploration())
            return false;

        // 이미 등장했다면 다시 등장하지 않음
        if (mazeGamblerAppeared)
            return false;

        // 다른 이벤트 진행 중이라면 등장하지 않음
        if (!roomManager.CanStartMazeGamblerEvent() ||
            mazeGamblerPhase != MazeGamblerPhase.None)
            return false;

        // 10턴이 지난 뒤부터 등장 가능
        if (roomManager.MazeMoveCount < roomManager.mazeGamblerStartMove)
            return false;

        // 등장에 필요한 매니저 확인
        if (roomManager.dialogueManager == null ||
            roomManager.inventoryManager == null ||
            roomManager.playerStatus == null)
            return false;

        // 랜덤 등장 확률 판정
        if (Random.value >= roomManager.mazeGamblerChance)
            return false;

        // 등장한 순간 기록
        // 이후에는 다시 등장하지 않음
        mazeGamblerAppeared = true;

        mazeGamblerPhase = MazeGamblerPhase.Talking;

        HideMazeGamblerButtons();

        ShowGamblerImage();

        roomManager.dialogueManager.StartDialogue(
            new string[]
            {
            "* 미궁의 한쪽에서 낯선 인물이 모습을 드러냈다.",
            "* 그는 손에 윷가락 하나를 들고 있었다.",
            "도박꾼: \"어서 오게, 이방인.\"",
            "도박꾼: \"나와 재미있는 승부를 해보지 않겠나?\"",
            "도박꾼: \"모 아니면 도. 운을 시험해 보라고.\""
            },
            () =>
            {
                ShowMazeGamblerChoices(false);
            }
        );

        return true;
    }

    private void ShowGamblerImage()
    {
        if (roomManager.gamblerImage == null)
            return;

        roomManager.gamblerImage.SetActive(true);

        if (roomManager.gamblerCanvasGroup != null)
        {
            roomManager.gamblerCanvasGroup.alpha = 1f;
        }

        roomManager.gamblerImage.transform.localScale = Vector3.one;
    }

    private IEnumerator FadeOutGamblerImage()
    {
        if (roomManager.gamblerImage == null)
            yield break;

        if (roomManager.gamblerCanvasGroup == null)
        {
            roomManager.gamblerImage.SetActive(false);
            yield break;
        }

        float elapsed = 0f;
        Vector3 startScale = Vector3.one;
        Vector3 endScale = Vector3.one * roomManager.gamblerShrinkScale;

        while (elapsed < roomManager.gamblerFadeDuration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / roomManager.gamblerFadeDuration;

            roomManager.gamblerCanvasGroup.alpha = Mathf.Lerp(1f, 0f, t);
            roomManager.gamblerImage.transform.localScale = Vector3.Lerp(startScale, endScale, t);

            yield return null;
        }

        roomManager.gamblerCanvasGroup.alpha = 0f;
        roomManager.gamblerImage.transform.localScale = endScale;
        roomManager.gamblerImage.SetActive(false);
    }

    private void HideMazeGamblerButtons()
    {
        roomManager.leftButton.SetActive(false);
        roomManager.frontButton.SetActive(false);
        roomManager.rightButton.SetActive(false);
        roomManager.backButton.SetActive(false);
    }

    private void ShowMazeGamblerChoices(bool secondGame)
    {
        HideYutResult();

        mazeGamblerPhase = secondGame
            ? MazeGamblerPhase.SecondChoice
            : MazeGamblerPhase.FirstChoice;

        roomManager.leftButton.SetActive(true);
        roomManager.rightButton.SetActive(true);
        roomManager.frontButton.SetActive(false);
        roomManager.backButton.SetActive(false);

        roomManager.SetMazeButtonLabel(
            roomManager.leftButton,
            secondGame ? "더 도전한다" : "승부한다"
        );

        roomManager.SetMazeButtonLabel(
            roomManager.rightButton,
            secondGame ? "그만둔다" : "거절한다"
        );

        roomManager.dialogueText.text = secondGame
            ? "도박꾼: \"혹시 더 큰 보상을 원해? 위험은 커질 거야.\""
            : "* 도박꾼의 제안을 받아들이겠는가?";
    }


    private void PlayMazeGamblerFirst()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();
        HideYutResult();

        // 결과만 미리 결정 (0: 모, 1: 도)
        bool isMo = Random.Range(0, 2) == 0;

        // 아직 HP와 아이템은 변경하지 않음
        int damage = 0;

        if (!isMo)
        {
            // 적용 예정 피해량만 계산
            damage = Mathf.Min(
                10,
                Mathf.Max(0, roomManager.playerStatus.currentHP - 1)
            );
        }

        // 결과 공개를 기다리는 상태로 저장
        pendingYutIsMo = isMo;
        pendingYutRound = 1;
        pendingYutDamage = damage;
        yutResultPending = true;

        roomManager.dialogueManager.StartDialogue(
            new string[]
            {
            "* 유나는 조심스럽게 윷가락을 집어 들었다.",
            "* 그리고 바닥을 향해 던졌다.",
            isMo
                ? "* 결과는 모!"
                : "* 결과는 도!",
            isMo
                ? "도박꾼: \"축하하네! 회복 물약을 하나 주지.\""
                : $"도박꾼: \"아쉽군! 네 체력을 가져가지.\""
            },
            () =>
            {
                ShowMazeGamblerChoices(true);
            }
        );
    }


    private void PlayMazeGamblerSecond()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();
        HideYutResult();

        // 결과만 미리 결정 (0: 모, 1: 빽도)
        bool isMo = Random.Range(0, 2) == 0;

        int damage = 0;
        int healedHP = 0;

        if (isMo)
        {
            // 실제 회복은 아직 하지 않고 예정 회복량 계산
            healedHP = Mathf.Min(
                25,
                Mathf.Max(0,
                    roomManager.playerStatus.maxHP - roomManager.playerStatus.currentHP)
            );
        }
        else
        {
            // 실제 피해는 아직 주지 않고 예정 피해량 계산
            damage = Mathf.Min(
                20,
                Mathf.Max(0, roomManager.playerStatus.currentHP - 1)
            );
        }

        pendingYutIsMo = isMo;
        pendingYutRound = 2;
        pendingYutDamage = damage;
        yutResultPending = true;

        roomManager.dialogueManager.StartDialogue(
            new string[]
            {
            "도박꾼: \"키히히. 그럼 좋아.\"",
            "* 도박꾼은 윷가락 하나를 들더니 앞 면에 \"X\"를 치고 유나에게 건넸다.",
            "도박꾼: \"모 아니면 도가 아닌 모 아니면 빽도로!\"",
            "도박꾼: \"빽도가 나오면 더 큰 위험을 감수해야 할 거다. 자, 던져!\"",
            "* 유나는 다시 한번 윷가락을 던졌다.",
            isMo ? "* 결과는 모!" : "* 결과는 빽도!",
            isMo
                ? $"* 회복 물약 1개를 획득하고 HP를 {healedHP} 회복했다."
                : $"* HP가 {damage} 감소했다."
            },
            () =>
            {
                StartMazeGamblerFarewell();
            }
        );
    }


    private void ApplyPendingYutResult()
    {
        // 결과를 이미 적용했다면 중복 처리하지 않음
        if (!yutResultPending)
            return;

        if (roomManager.playerStatus == null || roomManager.inventoryManager == null)
            return;

        // 한 번만 적용
        yutResultPending = false;

        if (pendingYutIsMo)
        {
            // 모: 승리 보상
            roomManager.inventoryManager.AddItem("회복 물약");

            // 두 번째 승부에서 승리하면 HP도 회복
            if (pendingYutRound == 2)
            {
                roomManager.playerStatus.Heal(25);
            }
        }
        else
        {
            // 도 또는 빽도: HP 감소
            int damage = Mathf.Min(
                pendingYutDamage,
                Mathf.Max(0, roomManager.playerStatus.currentHP - 1)
            );

            if (damage > 0)
            {
                roomManager.playerStatus.TakeDamage(damage);
            }
        }

        pendingYutRound = 0;
        pendingYutDamage = 0;
    }



    private void ShowYutResult(bool isMo)
    {
        if (roomManager.yutResultImage == null ||
            roomManager.yutResultImageObject == null)
            return;

        Sprite selectedSprite = isMo
            ? roomManager.yutMoSprite
            : roomManager.yutDoSprite;

        if (selectedSprite == null)
            return;

        roomManager.yutResultImage.sprite = selectedSprite;
        roomManager.yutResultImageObject.SetActive(true);
    }

    private void HideYutResult()
    {
        if (roomManager.yutResultImageObject != null)
            roomManager.yutResultImageObject.SetActive(false);
    }

    private void PlayYutThrowSound()
    {
        if (roomManager.yutAudioSource != null &&
            roomManager.yutThrowSound != null)
        {
            roomManager.yutAudioSource.PlayOneShot(roomManager.yutThrowSound);
        }
    }


    private void HandleYutDialogueLine(string line)
    {
        // 미궁 도박꾼 이벤트에서만 동작
        if (!roomManager.IsMazeExploration() ||
            mazeGamblerPhase != MazeGamblerPhase.Talking)
            return;

        // 윷을 던지는 순간
        if (line.Contains("바닥을 향해 던졌다") ||
            line.Contains("다시 한번 윷가락을 던졌다"))
        {
            HideYutResult();
            PlayYutThrowSound();
        }
        // 모 결과 공개
        else if (line.Contains("결과는 모!"))
        {
            ShowYutResult(true);

            // 여기서 아이템 지급 / HP 회복
            ApplyPendingYutResult();
        }
        // 도 결과 공개
        else if (line.Contains("결과는 도!"))
        {
            ShowYutResult(false);

            // 여기서 HP 감소
            ApplyPendingYutResult();
        }
        // 빽도 결과 공개
        else if (line.Contains("결과는 빽도!"))
        {
            // 빽도 전용 이미지는 아직 없음
            HideYutResult();

            // 여기서 HP 감소
            ApplyPendingYutResult();
        }
    }

    // 첫 제안을 거절한 경우
    private void DeclineMazeGambler()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();

        roomManager.dialogueManager.StartDialogue(
            new string[]
            {
            "도박꾼: \"시시한 놈이네.\"",
            "* 도박꾼은 기척도 없이 사라졌다."
            },
            () =>
            {
                ShowMazeGamblerContinue();
            }
        );
    }



    // 승부에 참여한 뒤 작별하는 경우
    private void StartMazeGamblerFarewell()
    {
        mazeGamblerPhase = MazeGamblerPhase.Talking;
        HideMazeGamblerButtons();

        roomManager.dialogueManager.StartDialogue(
            new string[]
            {
            "유나: \"근데 당신은 누구세요?\"",
            "도박꾼: \"나? 신경쓰지 말게. 가던 길이나 가라고, 이방인.\"",
            "* 그리고 주인은 유나가 더 말할 틈도 없이 곧바로 사라졌다."
            },
            () =>
            {
                ShowMazeGamblerContinue();
            }
        );
    }

    // 도박꾼 이벤트 종료 후 탐험 버튼 표시
    private void ShowMazeGamblerContinue()
    {
        if (!roomManager.IsMazeExploration())
            return;

        mazeGamblerPhase = MazeGamblerPhase.ReadyToLeave;

        // 도박꾼이 떠났으므로 이미지 숨기기
        if (roomManager.gamblerImage != null)
        {
            StartCoroutine(FadeOutGamblerImage());
        }

        HideMazeGamblerButtons();

        roomManager.frontButton.SetActive(true);
        roomManager.SetMazeButtonLabel(roomManager.frontButton, "탐험 계속");

        roomManager.dialogueText.text =
            "* 도박꾼이 사라졌다. 다시 길을 떠날 수 있다.";
    }


}
