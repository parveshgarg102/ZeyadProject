using UnityEngine;
using System.Collections;
using TMPro;

public class LobbyManager : MonoBehaviour
{
    [Header("Path Points")]
    public Transform[] points;

    [Header("Movement")]
    public float moveSpeed = 1.2f;
    public float rotateSpeed = 3f;
    public float stopDistance = 0.025f;

    [Header("Player Detection")]
    public float waitPlayerDistance = 4f;

    [Header("Delays")]
    public float startDelay = 5f;
    public float messageDelay = 4f;
    public float afterMessageDelay = 2f;

    [Header("UI")]
    public GameObject uiPanel;
    public TextMeshProUGUI messageText;

    [Header("Animation")]
    public Animator animator;

    int index = 0;
    bool isMoving = false;
    bool waitingForPlayer = false;
    bool isProcessing = false;

    Transform player;

    // -------------------- START --------------------
    IEnumerator Start()
    {
        // VR PLAYER = MAIN CAMERA
        GameObject cam = Camera.main.gameObject;
        cam.tag = "Player";
        player = cam.transform;

        yield return new WaitForSeconds(2f);
        // Welcome
        ShowMessage("You have now entered Zayed University.");
        Speak("You have now entered Zayed University.");

        yield return new WaitForSeconds(startDelay);

        HideMessage();
        isMoving = true;
    }

    // -------------------- UPDATE --------------------
    void Update()
    {
        if (index >= points.Length) return;

        if (isMoving)
        {
            MoveToPoint(points[index]);
        }

        if (waitingForPlayer && !isProcessing)
        {
            float d = HorizontalDistance(transform.position, player.position);
            if (d <= waitPlayerDistance)
            {
                StartCoroutine(HandlePoint());
            }
        }
    }

    // -------------------- MOVE --------------------
    void MoveToPoint(Transform target)
    {
        Vector3 targetPos = target.position;
        targetPos.y = transform.position.y; // height lock

        // Move
        transform.position = Vector3.MoveTowards(
            transform.position,
            targetPos,
            moveSpeed * Time.deltaTime
        );

        // Rotate
        Vector3 dir = targetPos - transform.position;
        if (dir != Vector3.zero)
        {
            Quaternion rot = Quaternion.LookRotation(dir);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                rot,
                rotateSpeed * Time.deltaTime
            );
        }

        animator.SetBool("isWalking", true);
       // animator.SetBool("isIdle", false);

        // Stop check
        Vector3 delta = targetPos - transform.position;
        if (delta.sqrMagnitude <= stopDistance * stopDistance)
        {
            // SNAP EXACT
            transform.position = targetPos;
            transform.rotation = target.rotation;
            StopAtPoint();
        }
    }

    // -------------------- STOP --------------------
    void StopAtPoint()
    {
        if (!isMoving) return;

        isMoving = false;
        waitingForPlayer = true;

        animator.SetBool("isWalking", false);
       // animator.SetBool("isIdle", true);
    }

    // -------------------- HANDLE POINT --------------------
    IEnumerator HandlePoint()
    {
        isProcessing = true;

        yield return new WaitForSeconds(messageDelay);

        string msg = GetPointMessage(index);
        ShowMessage(msg);
        Speak(msg);

        // Look at player while speaking
        LookAtPlayer();

        yield return new WaitForSeconds(afterMessageDelay);

        HideMessage();

        waitingForPlayer = false;
        isProcessing = false;
        index++;
        isMoving = true;
    }

    // -------------------- HELPERS --------------------
    float HorizontalDistance(Vector3 a, Vector3 b)
    {
        a.y = 0;
        b.y = 0;
        return Vector3.Distance(a, b);
    }

    void LookAtPlayer()
    {
        Vector3 dir = player.position - transform.position;
        dir.y = 0;
        if (dir != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(dir);
    }

    string GetPointMessage(int i)
    {
        switch (i)
        {
            case 0:
                return "This is the Red Room, from where the university walkthrough begins.";
            case 1:
                return "This is the computer lab, where students work on practical assignments and research.";
            case 2:
                return "This is the classroom area, where regular lectures and seminars are conducted.";
            default:
                return "Let us move forward to the next area.";
        }
    }

    void ShowMessage(string msg)
    {
        uiPanel.SetActive(true);
        messageText.text = msg;
    }

    void HideMessage()
    {
        uiPanel.SetActive(false);
        messageText.text = "";
    }

    void Speak(string text)
    {
        TTS.Speak(text); // Your existing TTS system
    }
}
