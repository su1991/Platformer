using UnityEngine;
using UnityEngine.SceneManagement;

public class SettingsManager : MonoBehaviour
{
    public GameObject mainMenuPanel;
    public GameObject settingsPanel;
    public GameObject displayPage;
    public GameObject audioPage;
    public GameObject controlsPage;


    public string Displaysettings = "Displaysettings";
    public string Audiosettings = "Audiosettings";


    public string controlsd= "controlsmenu";

    void Start()
    {
        Show(mainMenuPanel);
    }

    
    void Show(GameObject page)
    {
        mainMenuPanel.SetActive(page == mainMenuPanel);
        settingsPanel.SetActive(page == settingsPanel);
        displayPage.SetActive(page == displayPage);
        audioPage.SetActive(page == audioPage);
        controlsPage.SetActive(page == controlsPage);
    }

    
   
    public void OpenDisplay() {



        SceneManager.LoadScene(Displaysettings);


    }
    public void OpenAudio() { SceneManager.LoadScene(Audiosettings); }
    public void OpenControls() { SceneManager.LoadScene(controlsd); }
    public void BackToSettings() { Show(settingsPanel); }
    public void BackToMainMenu() { Show(mainMenuPanel); }

    // audio page
    public void SetVolume(float value)
    {
        AudioListener.volume = value;   // 0 to 1
    }

    // display page
    public void SetFullscreen(bool isFull)
    {
        Screen.fullScreen = isFull;
    }
}