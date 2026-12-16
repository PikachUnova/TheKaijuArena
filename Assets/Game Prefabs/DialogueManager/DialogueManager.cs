
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.EventSystems;
using System.Linq;
using Unity.VisualScripting;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager dialogueManager;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private DialogueData currentDialogue;
    private int currentLineIndex;
    private bool isLastLine;

    [Header("Choice UI")]
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private Button choiceButtonPrefab;
    [SerializeField] private DialogueChoiceEvents choiceEvents;

    [Header("Typewriter Settings")]
    [SerializeField] private float typingSpeed = 0.035f;
    private Coroutine typingCoroutine;
    private string currentLineText;
    private string currentLineID;
    private bool isTyping;
    private DialogueChoice[] currentLineChoices;
    

    private void Awake()
    {
        if (DialogueManager.dialogueManager != null)
        {
            Destroy(this.gameObject);
            return;
        }
        dialogueManager = this;
        dialoguePanel.SetActive(false);
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (isTyping)
            {
                FinishTyping();
                return;
            }

            if (choicesContainer.childCount > 0)
                return;
            TriggerCurrentLineEvent();
            if (isLastLine)
            {
                EndDialogue();
            }
            else
            {
                DisplayNextLine();
            }
        }
    }

    public void ReplaceDialogue(DialogueData newDialogue)
    {
        StopTyping();
        currentDialogue = null;
        currentDialogue = newDialogue;
        currentLineIndex = 0;
        isLastLine = false;
    }

    public void StartDialogue(DialogueData dialogue)
    {
        if (dialogue == null ||
            dialogue.dialogueLines == null ||
            dialogue.dialogueLines.Length == 0)
        {
            Debug.LogWarning("Dialogue is empty!");
            return;
        }
        StopTyping();
        ClearChoices();

        currentDialogue = dialogue;
        isTyping = false;
        isLastLine = false;
        currentLineIndex = 0;

        dialoguePanel.SetActive(true);
        nameText.text = currentDialogue.characterName;

        DisplayNextLine();
    }

    
    private void DisplayNextLine()
    {
        if (currentDialogue == null)
            return;

        if (currentLineIndex >= currentDialogue.dialogueLines.Length)
        {
            EndDialogue();
            return;
        }

        DialogueLine line = currentDialogue.dialogueLines[currentLineIndex];
        currentLineID = line.lineID;
        currentLineText = line.dialogueText ?? "";
        dialogueText.text = "";

        currentLineIndex++;

        isLastLine = line.endDialogue;
        currentLineChoices = line.choices;
        
        typingCoroutine = StartCoroutine(TypeText(currentLineText));
    }

    private IEnumerator TypeText(string text)
    {
        isTyping = true;
        dialogueText.text = "";

        foreach (char letter in text)
        {
            dialogueText.text += letter;
            yield return new WaitForSeconds(typingSpeed);
        }

        isTyping = false;
        typingCoroutine = null;

        DisplayChoices(currentLineChoices);
    }

    private void FinishTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        dialogueText.text = currentLineText;
        isTyping = false;

        DisplayChoices(currentLineChoices);
    }

    private void StopTyping()
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = false;
    }


    public void EndDialogue()
    {
        StopTyping();
        ClearChoices();

        dialoguePanel.SetActive(false);

        currentDialogue = null;
        currentLineIndex = 0;
        currentLineText = null;
        currentLineChoices = null;
        isLastLine = false;

        GameObject npc = GameObject.FindWithTag("NPC");
        if (npc != null)
        StartCoroutine(npc.GetComponent<NPCInteractable>().FinishTalking());
    }

    public bool IsPanelActive()
    {
        return dialoguePanel.activeSelf;
    }
    
    private void DisplayChoices(DialogueChoice[] choices)
    {
        ClearChoices();

        if (choices == null || choices.Length == 0)
            return;

        foreach (DialogueChoice choice in choices)
        {
            Button button = Instantiate(
                choiceButtonPrefab,
                choicesContainer
            );

            TMP_Text buttonText = button.GetComponentInChildren<TMP_Text>();

            buttonText.text = choice.choiceText;

            button.onClick.AddListener(() =>
            {
                ClearChoices();
                currentLineIndex = choice.nextLineIndex;
                DisplayNextLine();
            });
        }
        SelectFirstButton();
    }

    private void TriggerCurrentLineEvent()
    {
        if (choiceEvents != null && !string.IsNullOrEmpty(currentLineID))
        {
            choiceEvents.InvokeChoice(currentLineID);
        }

        currentLineID = null;
    }

    private void ClearChoices()
    {
        if (choicesContainer == null)
            return;

        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }
    }

    public void SelectFirstButton()
    {
        Button firstButton = GetComponentsInChildren<Button>(true)
            .FirstOrDefault(button => button.gameObject.activeInHierarchy
                                && button.interactable);
        if (firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }
    }


}
