using UnityEngine;
using TMPro;

public class RedRoomManager : MonoBehaviour
{
    public static RedRoomManager Instance;

    public Canvas warningCanvas;
    public TextMeshProUGUI warningText;
    public AudioSource warningAudio;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        warningCanvas.enabled = false;
    }

    public void ShowWarning(string msg)
    {
        warningText.text = msg;
        warningCanvas.enabled = true;

        if (warningAudio && !warningAudio.isPlaying)
            warningAudio.Play();

        CancelInvoke(nameof(Hide));
        Invoke(nameof(Hide), 4f);
    }

    void Hide()
    {
        warningCanvas.enabled = false;
    }
}
