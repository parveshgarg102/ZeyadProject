using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;
using UnityEngine.SceneManagement;

using System.Collections;

public class RedRoomExit : MonoBehaviour
{
    public DynamicMoveProvider moveProvider;
    public Animator anim;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            moveProvider.enabled = true;

            ScoreManager.Instance.AddScore(50);

            RedRoomManager.Instance.ShowWarning(
                "Red Room completed successfully!"
            );
            if(!anim.enabled){
anim.enabled=true;
            }

            TTS.Speak("Red Room completed successfully!");
StartCoroutine(Dealy());
            
        }
    }

       IEnumerator Dealy()
    {
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene("Laboratory Scene");
        
    }

}
