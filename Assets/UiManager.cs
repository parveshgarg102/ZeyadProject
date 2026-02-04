using UnityEngine;
using UnityEngine.SceneManagement;

public class UiManager : MonoBehaviour
{

    public GameObject languagePanel;
    public GameObject welcomePanel;
    public GameObject loginPanel;
    public GameObject avatarPanel;



    public static string language= "Arabic";
    public void SelectLanguage(string value)
    {
        language = value;
        languagePanel.SetActive(false);
        welcomePanel.SetActive(true);
    }

    public void LoginMethod()
    {
        loginPanel.SetActive(true);
        welcomePanel.SetActive(false);
    }

    public void SelectAvatar(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
