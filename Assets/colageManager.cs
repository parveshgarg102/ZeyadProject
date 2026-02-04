using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;

public class colageManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   IEnumerator Start()
    {
        yield return new WaitForSeconds(10f);
         SceneManager.LoadScene("Lobby");

    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
