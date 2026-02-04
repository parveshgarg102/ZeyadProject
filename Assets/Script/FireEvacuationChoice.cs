using UnityEngine;

public class FireEvacuationChoice : MonoBehaviour
{
    public bool isCorrectChoice;

    public void SelectChoice()
    {
        if (isCorrectChoice)
        {
            ScoreManager.Instance.AddScore(30);

            RedRoomManager.Instance.ShowWarning(
                "Correct choice. Always use stairs during a fire."
            );
        }
        else
        {
            ScoreManager.Instance.AddScore(5);

            RedRoomManager.Instance.ShowWarning(
                "Incorrect. Never use lifts during a fire."
            );
        }
    }
}
