
using UnityEngine;
using UnityEngine.Events;
using System;
using System.Collections.Generic;

[Serializable]
public class TriggerEvent
{
    public string lineID;
    public UnityEvent onSelected;
}

public class DialogueChoiceEvents : MonoBehaviour
{
    [SerializeField]
    private List<TriggerEvent> choiceEvents;

    public void InvokeChoice(string choiceID)
    {
        TriggerEvent choiceEvent =
            choiceEvents.Find(x => x.lineID == choiceID);

        if (choiceEvent != null)
        {
            choiceEvent.onSelected?.Invoke();
        }
    }
}

