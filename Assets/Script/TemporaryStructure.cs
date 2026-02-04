using UnityEngine;
using System.Collections;

public class TemporaryStructure : MonoBehaviour
{
    bool triggered;

    private void OnCollisionEnter(Collision collision)
    {
        if (triggered) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            triggered = true;
            StartCoroutine(Shake());
        }
    }

    IEnumerator Shake()
    {
        Vector3 startPos = transform.position;
        Time.timeScale = 0.4f;

        for (int i = 0; i < 12; i++)
        {
            transform.position = startPos + Random.insideUnitSphere * 0.05f;
            yield return new WaitForSecondsRealtime(0.04f);
        }

        transform.position = startPos;
        Time.timeScale = 1f;

        ScoreManager.Instance.AddScore(5);

        RedRoomManager.Instance.ShowWarning(
            "Temporary structures are unstable. Do not push them."
        );
    }
}
