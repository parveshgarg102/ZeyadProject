using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;
using System.Collections;

public class ProhibitedPhone : MonoBehaviour
{
    XRGrabInteractable grab;
    Rigidbody rb;
    bool triggered =false;
    public GameObject panel;
    void Start()
    {
        grab = GetComponent<XRGrabInteractable>();
        rb = GetComponent<Rigidbody>();
        grab.selectEntered.AddListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        if (triggered) return;
        triggered = true;

        rb.isKinematic = true;
        grab.enabled = false;
        panel.SetActive(true);
        GetComponent<AudioSource>().Play();

        TTS.Speak("Mobile phones are prohibited in sensitive areas.");

       StartCoroutine(dealy());
    }
 IEnumerator dealy()
    {
        yield return new WaitForSeconds(4);
 gameObject.SetActive(false);
    }

    
}
