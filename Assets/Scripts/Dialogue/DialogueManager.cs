using System;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class DialogueManager : MonoBehaviour
{
    // el personaje debería tener opciones de diálogo que el jugador pueda elegir
    // por lo que hay que ramificar las conversaciones según las elecciones del jugador
    public static DialogueManager Instance { get; private set; }
    [SerializeField] private GameObject dialogueUI;
    [SerializeField] private TextMeshProUGUI characterNameText;
    [SerializeField] private TextMeshProUGUI dialogueText;

    [Header("Botones")]
    [SerializeField] private GameObject moreButton;
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject endButton;

    private DialogueData currentDialogue;
    private int currentLineIndex;
    private int currentPage;

    public void ShowLine()
    {
        DialogueLine line = currentDialogue.dialogueLines[currentLineIndex];
        characterNameText.text = line.characterName;
        dialogueText.text = line.dialogueText;

        currentPage = 1;
        dialogueText.pageToDisplay = currentPage;
        dialogueText.ForceMeshUpdate();
        UpdateButtons();
    }

    public void NextLine()
    {
        if (currentDialogue == null) return;

        if (HasMorePages())
        {
            currentPage++;
            dialogueText.pageToDisplay = currentPage;
            UpdateButtons();
            return;
        }

        currentLineIndex++;
        if (currentLineIndex >= currentDialogue.dialogueLines.Length)
        {
            EndDialogue();
        }
        else
        {
            ShowLine();
        }
    }

    private bool HasMorePages()
    {
        return currentPage < dialogueText.textInfo.pageCount;
    }

    private void UpdateButtons()
    {
        bool more = HasMorePages();
        moreButton.SetActive(more);
        nextButton.SetActive(!more);
        endButton.SetActive(!more && currentLineIndex >= currentDialogue.dialogueLines.Length - 1);
    }

    public void StartDialogue(DialogueData dialogueData)
    {
        GameManager.PersistentGameManager.blockInteraction = true;
        currentDialogue = dialogueData;
        dialogueUI.SetActive(true);
        currentLineIndex = 0;
        ShowLine();
    }

    public void EndDialogue()
    {
        dialogueUI.SetActive(false);
        GameManager.PersistentGameManager.blockInteraction = false;
        currentDialogue = null;
    }

    private void Awake()
    {
        Instance = this;
        dialogueText.overflowMode = TextOverflowModes.Page;
        dialogueUI.SetActive(false);
    }
}
