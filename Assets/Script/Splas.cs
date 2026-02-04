using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Splas : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    IEnumerator Start()
    {
        yield return new WaitForSeconds(3);
        loadSceen("LanguageScene");
    }

    void loadSceen(string nextSceneName)
    {


        SceneManager.LoadScene(nextSceneName);
        // other.GetComponent<LobbyManager>()
        //  other.GetComponent<LobbyManager>().MoveToPoint();
    }
}
