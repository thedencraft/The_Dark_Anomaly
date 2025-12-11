using System;
using UnityEngine;

public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject singleplayerUI, multiplayerUI, optionsUI, areYouSureUI;
    
    
    public void SinglePlayerButton()
    {
        singleplayerUI.SetActive(true);
        multiplayerUI.SetActive(false);
        optionsUI.SetActive(false);
        areYouSureUI.SetActive(false);
    }
    public void CancelSinglePlayerButton()
    {
        singleplayerUI.SetActive(false);
    }
    
    public void MultiplayerButton()
    {
        singleplayerUI.SetActive(false);
        multiplayerUI.SetActive(true);
        optionsUI.SetActive(false);
        areYouSureUI.SetActive(false);
    }
    public void CancelMultiplayerButton()
    {
        multiplayerUI.SetActive(false);
    }

    public void OptionsButton()
    {
        singleplayerUI.SetActive(false);
        multiplayerUI.SetActive(false);
        optionsUI.SetActive(true);
        areYouSureUI.SetActive(false);
    }
    public void CancelOptionsButton()
    {
        optionsUI.SetActive(false);
    }

    public void QuitGame()
    {
        singleplayerUI.SetActive(false);
        multiplayerUI.SetActive(false);
        optionsUI.SetActive(false);
        areYouSureUI.SetActive(true);
    }
    public void NoQuitGame()
    {
        areYouSureUI.SetActive(false);
    }
    public void YesQuitGame()
    {
        Application.Quit();
    }
}
