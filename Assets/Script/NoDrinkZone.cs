using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class NoDrinkZone : MonoBehaviour
{
    public GameObject panel;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Drink"))
        {
            // other.transform.position += Vector3.back * 0.4f;

            //ScoreManager.Instance.AddScore(5);

            // RedRoomManager.Instance.ShowWarning(
            //     "Eating or drinking in labs is strictly prohibited."
            //);
            GetComponent<AudioSource>().Play();
            panel.SetActive(true);
            gameObject.GetComponent<Collider>().isTrigger=false;
            TTS.Speak("Eating or drinking in labs is strictly prohibited.");
        }
    }
}
