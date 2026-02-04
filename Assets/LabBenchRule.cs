using UnityEngine;

public class LabBenchRule : MonoBehaviour
{
    public Renderer benchRenderer;
    public Color warningColor = Color.red;

    private void OnCollisionEnter(Collision collision)
    {
        // Check if the object is a prohibited item (e.g., water bottle) [cite: 147]
        if (collision.gameObject.name.Contains("Bottle"))
        {
            // 1. Bench glows red [cite: 150]
            benchRenderer.material.SetColor("_EmissionColor", warningColor);

            // 2. Bottle is gently pushed back [cite: 151]
            Rigidbody rb = collision.gameObject.GetComponent<Rigidbody>();
            if (rb != null)
            {
                Vector3 pushDirection = (collision.transform.position - transform.position).normalized;
                rb.AddForce(pushDirection * 5f, ForceMode.Impulse);
            }

            // 3. AI Explanation [cite: 154]
            Debug.Log("AI: Eating and drinking are strictly prohibited in labs. [cite: 155]");
            Debug.Log("AI: Spills can cause chemical reactions or equipment failure. [cite: 156]");
        }
    }
}