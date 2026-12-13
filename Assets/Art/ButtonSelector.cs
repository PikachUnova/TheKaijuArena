using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Linq;
public class ButtonSelector : MonoBehaviour
{
    public static ButtonSelector instance;

    // Update is called once per frame
    public void FindButtons()
    {
        Button firstButton = GetComponentsInChildren<Button>(true)
            .FirstOrDefault(button => button.gameObject.activeInHierarchy
                                  && button.interactable);

        if (firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }
    }
}
