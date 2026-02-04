using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GuideAreaTrigger : MonoBehaviour
{
    [TextArea]
    public string message;

    public bool loadNextScene;
    public string nextSceneName;

    void OnTriggerEnter(Collider other)
    {


        SceneManager.LoadScene(nextSceneName);
        // other.GetComponent<LobbyManager>()
        //  other.GetComponent<LobbyManager>().MoveToPoint();
    }
}
