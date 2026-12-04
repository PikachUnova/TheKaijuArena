using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private TutorialManager tutorialManager;

    //Navigates the Player from one scene to another
    void OnTriggerEnter(Collider other)
    {   
        
        if (other.gameObject.CompareTag("Player") && tutorialManager != null && !tutorialManager.IsTutorialActive())
        {
            SceneManager.LoadScene("MonsterPlaza");
        }
    }

    
    
}