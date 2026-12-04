using UnityEngine;

public class TutorialSensor : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;

    // Update is called once per frame
    void Update()
    {
        if (tutorialManager == null) return;
        tutorialManager.RegisterAction(TutorialManager.TutorialAction.Movement);
        tutorialManager.RegisterAction(TutorialManager.TutorialAction.CameraMovement);
        tutorialManager.RegisterAction(TutorialManager.TutorialAction.Jump);
        tutorialManager.RegisterAction(TutorialManager.TutorialAction.Attack);
    }
}
