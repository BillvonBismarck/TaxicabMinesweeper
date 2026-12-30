using UnityEngine;
using UnityEngine.UI;


public class Timer : MonoBehaviour
{
    public float countdownTime = 120f;  // Default countdown duration; can be set by GameManager
    public float timeRemaining;        // Tracks time left in the countdown
    public bool isGameActive = false;   // Flag to control countdown state
    public Text timerText;   // Reference to TextMeshPro component for displaying time

    // Event to signal the end of the countdown
    public delegate void TimerEndedHandler();
    public event TimerEndedHandler OnTimerEnded;

    void Start()
    {
        // Optional: Initialize countdown to the default time
        timeRemaining = countdownTime;
        UpdateTimerUI();
    }

    void Update()
    {
        // Count down if the game is active and there is time remaining
        if (isGameActive && timeRemaining > 0)
        {
            timeRemaining -= Time.deltaTime;  // Decrement time
            UpdateTimerUI();                  // Update the timer display

            // Check if the countdown has reached zero
            if (timeRemaining <= 0)
            {
                timeRemaining = 0;            // Ensure time doesn’t go negative
                isGameActive = false;         // Stop the countdown
                OnTimerEnded?.Invoke();       // Trigger event for countdown end
                Debug.Log("Countdown reached zero - Game Over.");
            }
        }
    }

    // Start the countdown with a specific duration
    public void StartCountdown(float duration)
    {
        countdownTime = duration;             // Set the countdown duration
        timeRemaining = countdownTime;        // Reset time remaining
        isGameActive = true;                  // Activate countdown
        UpdateTimerUI();                      // Update display immediately
        Debug.Log("Countdown Started");
    }

    // Stop the countdown (can be called if needed)
    public void StopCountdown()
    {
        isGameActive = false;                 // Deactivate countdown
        Debug.Log("Countdown Stopped");
    }

    // Updates the displayed time on the UI
    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(timeRemaining / 60F);  // Calculate minutes
        int seconds = Mathf.FloorToInt(timeRemaining % 60F);  // Calculate seconds
        timerText.text = string.Format("{0:00}:{1:00}", minutes, seconds); // Format and display
    }
}