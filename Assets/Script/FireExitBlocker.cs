using UnityEngine;

public class FireExitBlocker : MonoBehaviour
{
    public Light exitLight;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Movable"))
        {
            if (exitLight)
                exitLight.color = Color.red;

            other.transform.position += Vector3.back * 0.5f;

            ScoreManager.Instance.AddScore(5);

            RedRoomManager.Instance.ShowWarning(
                "Fire exits must remain clear at all times."
            );
        }
    }
}
