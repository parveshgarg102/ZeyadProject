using UnityEngine;

public class RestrictedAreaDoor : MonoBehaviour
{
    public GameObject redBarrier;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
           redBarrier.SetActive(true);

            //ScoreManager.Instance.AddScore(20);

            //  RedRoomManager.Instance.ShowWarning(
            //    "Access denied. Restricted areas are for authorised personnel only."
            //);
            GetComponent<AudioSource>().Play();
            TTS.Speak("Access denied. Restricted areas are for authorised personnel only.");
        }
    }
}
