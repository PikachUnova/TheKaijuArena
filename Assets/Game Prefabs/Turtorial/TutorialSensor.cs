using UnityEngine;
using UnityEngine.InputSystem;

public class TutorialSensor : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;
    private InputAction m_talkAction;

    private bool specialUsed = false;

    void Start()
    {
        m_talkAction = InputSystem.actions.FindAction("Talk");
    }

    void Update()
    {
        //if(m_talkAction.WasPressedThisFrame())
        if(Input.GetKeyDown(KeyCode.O))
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
        if (Input.GetKeyDown(KeyCode.LeftShift) && (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D)))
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
            specialUsed = true;
        }

        if ((Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Alpha2)) && specialUsed)
            tutorialManager.RegisterAction(TutorialManager.TutorialAction.SpecialAbility);
        


    }
}
