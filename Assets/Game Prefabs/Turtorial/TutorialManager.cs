
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;
using UnityEngine.UIElements;

public class TutorialManager : MonoBehaviour
{
    private GameObject player;
    public enum TutorialAction
    {
        Movement,
        CameraMovement,
        Run,
        Jump,
        Shoot,
        Aim,
        SpecialAbility
    }

    [Header("Tutorial UI")]
    [SerializeField] private GameObject tutorialPanel;
    [SerializeField] private TMP_Text tutorialTitle;
    [SerializeField] private TMP_Text tutorialInstruction;
    [SerializeField] private TMP_Text tutorialProgress;
    [SerializeField] private GameObject trainer;
    [SerializeField] private GameObject particleEffect;

    private TutorialAction[] tutorialSteps =
    {
        TutorialAction.Movement,
        TutorialAction.CameraMovement,
        TutorialAction.Run,
        TutorialAction.Jump,
        TutorialAction.Shoot,
        TutorialAction.Aim,
        TutorialAction.SpecialAbility

    };
    private int currentStep = 0;
    private bool tutorialStarted = false;

    [SerializeField] private DialogueData dialogueTraining;
    [SerializeField] private DialogueData finishTraining;

    private void Start()
    {
        tutorialPanel.SetActive(false);
         player = GameObject.FindGameObjectWithTag("Player");
    }

    public void StartTutorial()
    {
        if (tutorialStarted || !player.GetComponent<PlayerMovement>().IsGrounded()) return;

        tutorialStarted = true;
        currentStep = 0;

        trainer.SetActive(true);
        if (particleEffect != null)
            Instantiate(particleEffect, trainer.transform.position, Quaternion.identity);

        DialogueManager.dialogueManager.StartDialogue(dialogueTraining);
        this.GetComponent<TutorialSensor>().enabled = false;
        player.GetComponent<PlayerMovement>().EnableMovement(false);
    }

    public void RevealInstructions()
    {
        this.GetComponent<TutorialSensor>().enabled = true;
        tutorialPanel.SetActive(true);
        player.GetComponent<PlayerMovement>().EnableMovement(true);
        ShowCurrentStep();
    }

    public void RegisterAction(TutorialAction action)
    {
        if (!tutorialStarted) return;
        if (currentStep >= tutorialSteps.Length) return;

        // Only accept the action required by the current step.
        if (action != tutorialSteps[currentStep]) return;
        Debug.Log("Tutorial action completed: " + action);
        currentStep++;

        if (currentStep >= tutorialSteps.Length)
        {
            DialogueManager.dialogueManager.StartDialogue(finishTraining);
            player.GetComponent<PlayerMovement>().EnableMovement(false);
        }
        else
            ShowCurrentStep();
    }

    private void ShowCurrentStep()
    {
        switch (tutorialSteps[currentStep])
        {
            case TutorialAction.Movement:
                tutorialTitle.text = "Movement";
                tutorialInstruction.text =
                    "Use W, A, S, D to move Rex around.";
                break;

            case TutorialAction.CameraMovement:
                tutorialTitle.text = "Camera Movement";
                tutorialInstruction.text =
                    "Move your mouse to look around.";
                break;

            case TutorialAction.Run:
                tutorialTitle.text = "Run";
                tutorialInstruction.text =
                    "Press LEFT SHIFT to run.";
                break;

            case TutorialAction.Jump:
                tutorialTitle.text = "Jump";
                tutorialInstruction.text =
                    "Press SPACEBAR to jump. Longer you hold the button, higher Rex will jump.";
                break;

            case TutorialAction.Shoot:
                tutorialTitle.text = "Shoot";
                tutorialInstruction.text =
                    "Press LEFT MOUSE BUTTON to shoot a fireball.";
                break;

            case TutorialAction.Aim:
                tutorialTitle.text = "Aim";
                tutorialInstruction.text =
                    "Press RIGHT MOUSE BUTTON to aim.";
                break;
            case TutorialAction.SpecialAbility:
                tutorialTitle.text = "Special Ability";
                tutorialInstruction.text =
                    "Press Q to unleash a powerful attack. The Yellow Bar on the bottom right shows how much sp does Rex have to use a special ability.";
                break;
        }

        tutorialProgress.text =
            "Step " + (currentStep + 1) +
            " / " + tutorialSteps.Length;
    }

    public void NextStep()
    {
        currentStep++;
        if (currentStep >= tutorialSteps.Length)
        { // Complete Tutorial
            DialogueManager.dialogueManager.StartDialogue(finishTraining);
            player.GetComponent<PlayerMovement>().EnableMovement(false);
            return;
        }
        ShowCurrentStep();
    }

    public void CompleteTutorial()
    {
        tutorialStarted = false;
        if (tutorialPanel != null)
            Destroy(tutorialPanel);
        
        if (trainer != null)
            Destroy(trainer);
        
        if (particleEffect!= null)
            Instantiate(particleEffect, trainer.transform.position, Quaternion.identity);
        AudioManager.audioManager.PlaySFX(14);
        Destroy(gameObject);
    }
}
