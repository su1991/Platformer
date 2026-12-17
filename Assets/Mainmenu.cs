using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameSceneName = "platform";
    public string settings = "Audio";
    public string inventory = "Inventory";

    public GameObject menuPanel;
    public GameObject settingsPanel;   

    void Start()
    {
        Time.timeScale = 1f;         
    }

    public void NewGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(settings);

    }
    public void invnetory()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(inventory);

    }


    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        menuPanel.SetActive(true);
    }

    public void QuitGame()
    {
        Application.Quit();
               
    }
}