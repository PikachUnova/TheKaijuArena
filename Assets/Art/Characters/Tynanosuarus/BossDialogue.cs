using UnityEngine;
using System.Collections;

public class BossDialogue : MonoBehaviour
{

    private bool hasTriggeredDefeat = false;
    [SerializeField] private DialogueData dialogueIntro;
    [SerializeField] private DialogueData dialogueDefeat;

    void Start()
    {
        StartBossIntro();
    }

    void Update()
    {
        if (hasTriggeredDefeat) return;

        if (this.GetComponent<EnemyHealth>() != null && this.GetComponent<EnemyHealth>().currentHealth <= 0)
        {
            StartBossDefeat();
            hasTriggeredDefeat = true;
        }
    }

    public void StartBossIntro()
    {
        DialogueManager.dialogueManager.StartDialogue(dialogueIntro);
        if (AudioManager.audioManager != null)
            AudioManager.audioManager.PlayTrack(3);
        StartCoroutine(EndCoversationTime(4f));
    }
    public void StartBossDefeat()
    {
        DialogueManager.dialogueManager.StartDialogue(dialogueDefeat);
        if (AudioManager.audioManager != null)
            AudioManager.audioManager.StopMusic();
        StartCoroutine(EndCoversationTime(2f));
    }

    private IEnumerator EndCoversationTime(float time)
    {
        yield return new WaitForSeconds(time);
        DialogueManager.dialogueManager.EndDialogue();
    }


}
