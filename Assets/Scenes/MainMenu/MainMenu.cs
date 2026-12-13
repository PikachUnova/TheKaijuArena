using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Linq;

public class MainMenu : MonoBehaviour
{
    private AudioSource audioSource;

    public AudioClip menuSoundtrack;

    public GameObject loadGameButton;

    private Button[] buttons;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(menuSoundtrack);

        // Check if there is saved game data
        if (SaveManager.Instance.saveData != null && SaveManager.Instance.saveData.HasSavedGame())
            loadGameButton.SetActive(true);
        else
            loadGameButton.SetActive(false);

        UpdateSelectedButton();
        
    }

    public void LoadGameOption()
    {
        
    }

    public void LoadGame()
    {
        StartCoroutine(DelayPlay(3f, "MonsterPlaza"));
    }

    private IEnumerator DelayPlay(float time, string sceneName)
    {
        yield return new WaitForSeconds(time);
        SceneManager.LoadScene(sceneName);
    }

    public void PlayNewGame()
    {
        if (SaveManager.Instance.saveData != null && SaveManager.Instance.saveData.HasSavedGame())
        {
            // Show a confirmation dialog to the player
            // If the player confirms, reset the save data and start a new game
            // If the player cancels, do nothing
            // For simplicity, we'll assume the player confirms here
            SaveManager.Instance.saveData.ResetSaveData();
        }
        StartCoroutine(DelayPlay(3f, "Rex'sHouse"));
    }


    public void UpdateSelectedButton()
    {
        Button firstButton = GetComponentsInChildren<Button>(true)
            .FirstOrDefault(button => button.gameObject.activeInHierarchy
                                  && button.interactable);

        if (firstButton != null)
        {
            EventSystem.current.SetSelectedGameObject(firstButton.gameObject);
        }
    }

    public void ExitGame()
	{
		Application.Quit();
	}

}
