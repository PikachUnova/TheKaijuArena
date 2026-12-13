
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TutorialManager : MonoBehaviour
{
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

    private void Start()
    {
        tutorialPanel.SetActive(false);
    }

    public void StartTutorial()
    {
        if (tutorialStarted) return;

        tutorialStarted = true;
        currentStep = 0;

        tutorialPanel.SetActive(true);
        trainer.SetActive(true);
        if (particleEffect != null)
        {
            Instantiate(particleEffect, trainer.transform.position, Quaternion.identity);
        }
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
            CompleteTutorial();
        }
        else
        {
            ShowCurrentStep();
        }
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
                    "Press Q to use Rex's special ability.";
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
        {
            CompleteTutorial();
            return;
        }

        ShowCurrentStep();
    }

    private void CompleteTutorial()
    {
        Debug.Log("Tutorial Completed!");
        Destroy(gameObject, 5f); // Destroy the tutorial manager after completion
    }
    internal bool IsTutorialActive()
    {
        return tutorialStarted;
    }

    private void OnDestroy()
    {
        tutorialStarted = false;
        if (tutorialPanel != null)
        {
            Destroy(tutorialPanel);
        }
        if (trainer != null)
        {
            Destroy(trainer);
        }
        if (tutorialStarted)
        {
            Instantiate(particleEffect, trainer.transform.position, Quaternion.identity);
        }
    }
}
