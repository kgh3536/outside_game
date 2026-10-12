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

        nextButton.SetActive(true);
        ShowDialogue();
    }

    public void NextDialogue()
    {
        dialogueIndex++;

        if(dialogueIndex >= dialogues.Length)
        {
            nextButton.SetActive(false);
            Action completed = onComplete;
            onComplete = null;
            completed?.Invoke();
            return;
        }

        ShowDialogue();
    }

    private void ShowDialogue()
    {
        dialogueText.text = dialogues[dialogueIndex];
    }
}
