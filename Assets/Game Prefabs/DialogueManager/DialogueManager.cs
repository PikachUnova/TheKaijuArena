
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Linq;

public class DialogueManager : MonoBehaviour
{
    public static DialogueManager dialogueManager;

    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private DialogueData currentDialogue;
    private int currentLineIndex;

    [Header("Choice UI")]
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private Button choiceButtonPrefab;
    [SerializeField] private DialogueChoiceEvents choiceEvents;

    [Header("Typewriter Settings")]
    [SerializeField] private float typingSpeed = 0.035f;

    private Coroutine typingCoroutine;
    private string currentLineText;
    private bool isTyping;

    private bool isLastLine;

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

            if (choicesContainer.childCount <= 0)
            {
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

        if (!isLastLine)
            SelectFirstButton();
    }

    public void ReplaceDialogue(DialogueData newDialogue)
    {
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

        currentLineText = line.dialogueText;
        currentLineIndex++;
        dialogueText.text = "";
        
        typingCoroutine = StartCoroutine(TypeText(currentLineText));

        DisplayChoices(line.choices);
        choiceEvents.InvokeChoice(line.lineID);

        // End after displaying this line if requested
        if (line.endDialogue)
        {
            isLastLine = true;
        }
        
    }

    private System.Collections.IEnumerator TypeText(string text)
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

        // Show choices after typing finishes
        DialogueLine previousLine =
            currentDialogue.dialogueLines[currentLineIndex - 1];

        DisplayChoices(previousLine.choices);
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
    }


    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        currentDialogue = null;
        currentLineIndex = 0;
        isLastLine = false;

        GameObject npc = GameObject.FindWithTag("NPC");
        StartCoroutine(npc.GetComponent<NPCInteractable>().FinishTalking());
    }

    public bool IsPanelActive()
    {
        return dialoguePanel.activeSelf;
    }
    
    private void DisplayChoices(DialogueChoice[] choices)
    {
        foreach (Transform child in choicesContainer)
        {
            Destroy(child.gameObject);
        }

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
                currentLineIndex = choice.nextLineIndex;
                DisplayNextLine();
            });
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
