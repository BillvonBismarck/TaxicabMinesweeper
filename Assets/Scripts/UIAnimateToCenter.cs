using UnityEngine;

public class UIAnimateToCenter : MonoBehaviour
{
    public Vector3 targetPosition = Vector3.zero; // Center position
    public float moveDuration = 1.0f; // Duration of the movement
    private Vector3 startPosition;
    private float elapsedTime = 0f;
    private bool shouldMove = false;

    private void Start()
    {
        // Set the start position to the current position (off-screen)
        startPosition = transform.localPosition;
    }

    private void Update()
    {
        if (shouldMove)
        {
            // Calculate the percentage of movement completed based on time
            elapsedTime += Time.deltaTime;
            float t = Mathf.Clamp01(elapsedTime / moveDuration);

            // Smoothly move the panel towards the center
            transform.localPosition = Vector3.Lerp(startPosition, targetPosition, t);

            // Stop moving once it reaches the target
            if (t >= 1.0f)
            {
                shouldMove = false;
            }
        }
    }

    // Call this method to start moving the panel
    public void TriggerMovement()
    {
        elapsedTime = 0f;
        shouldMove = true;
    }
}