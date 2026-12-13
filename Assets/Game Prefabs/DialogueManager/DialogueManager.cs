
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;
using System.Linq;

public class DialogueManager : MonoBehaviour
{
    [Header("Dialogue UI")]
    [SerializeField] private GameObject dialoguePanel;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text dialogueText;

    [SerializeField] private DialogueData currentDialogue;
    private int currentLineIndex;

    [Header("Choice UI")]
    [SerializeField] private Transform choicesContainer;
    [SerializeField] private Button choiceButtonPrefab;

    private bool isLastLine;

    private void Awake()
    {
        dialoguePanel.SetActive(false);
        StartDialogue(currentDialogue);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (choicesContainer.childCount == 0)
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
        if (Input.GetKeyDown(KeyCode.G))
            StartDialogue(currentDialogue);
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

        DialogueLine line =
            currentDialogue.dialogueLines[currentLineIndex];

        dialogueText.text = line.dialogueText;

        currentLineIndex++;

        DisplayChoices(line.choices);

        // End after displaying this line if requested
        if (line.endDialogue)
        {
            // We'll wait for the player to press E
            isLastLine = true;
        }
    }


    private void EndDialogue()
    {
        dialoguePanel.SetActive(false);
        currentDialogue = null;
        currentLineIndex = 0;
        isLastLine = false;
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

            TMP_Text buttonText =
                button.GetComponentInChildren<TMP_Text>();

            buttonText.text = choice.choiceText;

            button.onClick.AddListener(() =>
            {
                currentLineIndex = choice.nextLineIndex;
                DisplayNextLine();
            });
        }
        SelectFirstButton();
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
