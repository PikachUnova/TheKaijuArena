using UnityEngine;
using System.Collections;
using System.Data.Common;

public class NPCInteractable : MonoBehaviour
{
    private GameObject player;

    private bool isTalking = false;
    [SerializeField] private float turnSpeed = 180f; // degrees per second
    [SerializeField] private float facingThreshold = 90f; // degrees

    [SerializeField] private DialogueData dialoguePreBattle;
    [SerializeField] private DialogueData dialogueWin;
    [SerializeField] private DialogueData dialogueLoss;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player");
    }

    void Update()
    {
        if(isTalking)
            player.GetComponent<PlayerMovement>().SetLocomotive(0f);
    }

    public IEnumerator FinishTalking()
    {
        yield return new WaitForSeconds(1f);
        if (!CombatLevelSelector.levelSelector.IsActive())
        {
            isTalking = false;
            player.GetComponent<PlayerMovement>().EnableMovement(true);
        }
    }

    public void Speak()
    {
        if (isTalking)
            return;
        isTalking = true;
        player.GetComponent<PlayerMovement>().EnableMovement(false);
        StartCoroutine(Turn());
    }

    IEnumerator Turn()
    {
        while (!IsFacingPlayer())
        {
            LookAtPlayer();
            yield return null;
        }
        DialogueManager.dialogueManager.StartDialogue(dialoguePreBattle);
    }

    bool IsFacingPlayer()
    {
        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0f;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        float angle = Quaternion.Angle(transform.rotation, targetRotation);

        return angle < facingThreshold;
    }

    void LookAtPlayer()
    {
        if (player == null) return;

        Vector3 direction = player.transform.position - transform.position;
        direction.y = 0f;

        Quaternion targetRotation = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
    }

    public void StartConversationWin()
    {
        DialogueManager.dialogueManager.StartDialogue(dialogueWin);
        isTalking = true;
        player.GetComponent<PlayerMovement>().EnableMovement(false);
    }
    public void StartConversationLoss()
    {
        DialogueManager.dialogueManager.StartDialogue(dialogueLoss);
        isTalking = true;
        player.GetComponent<PlayerMovement>().EnableMovement(false);
    }


}
