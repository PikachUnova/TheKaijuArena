using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialSensor : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    private InputAction m_talkAction;

    void Start()
    {
        m_talkAction = InputSystem.actions.FindAction("Talk");
    }

    void Update()
    {
        if(m_talkAction.WasPressedThisFrame())
            tutorialManager.NextStep();

        // Check for player actions and notify the tutorial manager
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D))
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.Movement);
        }
        if (Input.GetAxis("Mouse X") != 0 || Input.GetAxis("Mouse Y") != 0)
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.CameraMovement);
        }
        if (Input.GetKeyDown(KeyCode.LeftShift) && (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.D)))
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.Run);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.Jump);
        }
        if (Input.GetMouseButtonDown(0)) // Left mouse button
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.Shoot);
        }
        if (Input.GetMouseButtonDown(1)) // Right mouse button
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.Aim);
        }
        if (Input.GetKeyDown(KeyCode.Q))
        {
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.SpecialAbility);
        }
        



    }
}
