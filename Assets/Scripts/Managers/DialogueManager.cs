using UnityEngine;
using TMPro;
using System;

public class DialogueManager : MonoBehaviour
{
    public TMP_Text dialogueText;
    public GameObject nextButton;

    private string[] dialogues;
    private int dialogueIndex;
    private Action onComplete;

    // 대사 진행 상태
    public bool IsDialogueActive { get; private set; } = false;

    // true: 대사 시작, false: 대사 종료
    public event Action<bool> OnDialogueStateChanged;

    public event Action<string> OnLineShown;

    public void StartDialogue(string[] lines, Action completed = null)
    {
        if (lines == null || lines.Length == 0)
        {
            completed?.Invoke();
            return;
        }

        dialogues = lines;
        dialogueIndex = 0;
        onComplete = completed;

        // 대사 시작 알림
        IsDialogueActive = true;
        OnDialogueStateChanged?.Invoke(true);

        if (nextButton != null)
            nextButton.SetActive(true);

        ShowDialogue();
    }

    public void NextDialogue()
    {
        if (!IsDialogueActive || dialogues == null)
            return;

        dialogueIndex++;

        if (dialogueIndex >= dialogues.Length)
        {
            if (nextButton != null)
                nextButton.SetActive(false);

            Action completed = onComplete;

            onComplete = null;
            dialogues = null;
            IsDialogueActive = false;

            // 기존 완료 콜백을 먼저 실행
            completed?.Invoke();

            // 완료 콜백에서 새로운 대사가 시작되었다면
            // 버튼 잠금을 유지
            if (!IsDialogueActive)
            {
                OnDialogueStateChanged?.Invoke(false);
            }

            return;
        }

        ShowDialogue();
    }

    private void ShowDialogue()
    {
        if (dialogueText == null ||
            dialogues == null)
            return;

        dialogueText.text = dialogues[dialogueIndex];

        // 현재 화면에 표시된 대사를 다른 스크립트에 알림
        OnLineShown?.Invoke(dialogueText.text);
    }

}
