using UnityEngine;
using System.Diagnostics;
public class TTS : MonoBehaviour
{
    AndroidJavaObject tts;


    private void Start()
    {
       
#if UNITY_ANDROID && !UNITY_EDITOR
        AndroidJavaClass unityPlayer =
            new AndroidJavaClass("com.unity3d.player.UnityPlayer");

        AndroidJavaObject activity =
            unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");

        tts = new AndroidJavaObject(
            "android.speech.tts.TextToSpeech",
            activity,
            null
        );
#endif
        

    }
    public static void SpeakEditor(string text)
    {
#if UNITY_EDITOR_WIN
        ProcessStartInfo psi = new ProcessStartInfo
        {
            FileName = "powershell",
            Arguments =
                $"-Command \"Add-Type –AssemblyName System.Speech;" +
                $"(New-Object System.Speech.Synthesis.SpeechSynthesizer).Speak('{text}')\"",
            CreateNoWindow = true,
            UseShellExecute = false
        };
        Process.Start(psi);
#else
        Debug.Log("TTS only works in Windows Editor");
#endif
    }

    public static void SpeakAndroid(string text)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
        if (tts != null)
            tts.Call<int>("speak", text, 0, null, null);
#endif
    }

    public static void Speak(string text)
    {
#if UNITY_ANDROID && !UNITY_EDITOR
SpeakAndroidProcess(text);
#endif

#if UNITY_EDITOR_WIN
        SpeakEditor(text);
#endif
    }
}
