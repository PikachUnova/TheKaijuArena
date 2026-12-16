using UnityEngine;

public class TutorialTrigger : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;

    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && tutorialManager != null)
        {
            tutorialManager.StartTutorial();
        }
    }
}
