using System;
using UnityEngine;

[System.Serializable]
public class DialogueLine
{
    public string lineID;
    public string dialogueText;
    public DialogueChoice[] choices;
    public bool endDialogue;
}

[System.Serializable]
public class DialogueChoice
{
    public string choiceText;
    public int nextLineIndex;
}

[CreateAssetMenu(fileName = "DialogueData", menuName = "Scriptable Objects/DialogueData")]

public class DialogueData : ScriptableObject
{
    public string characterName;
    public DialogueLine[] dialogueLines;
    

}
