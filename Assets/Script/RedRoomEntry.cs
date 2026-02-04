using System.Collections;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Samples.StarterAssets;

public class RedRoomEntry : MonoBehaviour
{
    public DynamicMoveProvider moveProvider;
    public AudioSource ambientSound;

    IEnumerator Start()
    {
        yield return new WaitForSeconds(3);
        gameObject.GetComponent<Collider>().isTrigger = true;
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //moveProvider.enabled = false;
            Debug.Log("Red Room enter");
            TTS.Speak("we are entering in the red Room");
            RedRoomManager.Instance.ShowWarning(
             "we are entering in the red Room"
         );
          //  gameObject.SetActive(false);
        }
    }
}
