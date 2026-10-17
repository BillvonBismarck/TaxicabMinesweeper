using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class UIPanelSlider : MonoBehaviour
{
    public RectTransform mainPanel; // The main UI Panel that slides in/out (e.g., the mode/difficulty switches)
    public RectTransform[] slidingPanels; // Other panels that should slide left when the main panel pops up
    public float slideSpeed = 500f; // Speed of the sliding animation
    public Vector2 mainPanelOffScreenPosition; // Position when the main panel is hidden
    public Vector2 mainPanelOnScreenPosition; // Position when the main panel is visible
    public Vector2 slidingPanelsOffset; // Offset for other panels to slide left
    public Button toggleButton; // Reference to the button that triggers the sliding
    public Button[] additionalToggleButtons; // Array of buttons that should toggle the panel when clicked
    private bool isPanelVisible = false;
    private bool isAnimating = false; // Lock to prevent rapid toggling
    private Vector2[] slidingPanelsOriginalPositions;

    void Start()
    {
        // Store the original positions of the sliding panels
        slidingPanelsOriginalPositions = new Vector2[slidingPanels.Length];
        for (int i = 0; i < slidingPanels.Length; i++)
        {
            slidingPanelsOriginalPositions[i] = slidingPanels[i].anchoredPosition;
        }

        // Set the initial position of the main panel (off-screen)
        mainPanel.anchoredPosition = mainPanelOffScreenPosition;

        // Add the TogglePanel method as a listener to the toggle button click event
        if (toggleButton != null)
        {
            toggleButton.onClick.AddListener(TogglePanel);
        }
        else
        {
            Debug.LogError("Toggle button is not assigned.");
        }

        // Add listeners to all buttons in the additionalToggleButtons array to toggle the panel
        foreach (Button button in additionalToggleButtons)
        {
            if (button != null)
            {
                button.onClick.AddListener(TogglePanel);
            }
            else
            {
                Debug.LogWarning("One of the additional toggle buttons is not assigned.");
            }
        }
    }

    public void TogglePanel()
    {
        if (isAnimating)
            return; // If an animation is already running, do nothing

        if (isPanelVisible)
        {
            StartCoroutine(SlideOut());
        }
        else
        {
            StartCoroutine(SlideIn());
        }

        isPanelVisible = !isPanelVisible;
    }

    private IEnumerator SlideIn()
    {
        isAnimating = true; // Lock the animation

        while (Vector2.Distance(mainPanel.anchoredPosition, mainPanelOnScreenPosition) > 0.1f)
        {
            mainPanel.anchoredPosition = Vector2.Lerp(
                mainPanel.anchoredPosition,
                mainPanelOnScreenPosition,
                Time.deltaTime * slideSpeed
            );

            for (int i = 0; i < slidingPanels.Length; i++)
            {
                slidingPanels[i].anchoredPosition = Vector2.Lerp(
                    slidingPanels[i].anchoredPosition,
                    slidingPanelsOriginalPositions[i] - slidingPanelsOffset,
                    Time.deltaTime * slideSpeed
                );
            }

            yield return null;
        }

        mainPanel.anchoredPosition = mainPanelOnScreenPosition;
        for (int i = 0; i < slidingPanels.Length; i++)
        {
            slidingPanels[i].anchoredPosition = slidingPanelsOriginalPositions[i] - slidingPanelsOffset;
        }

        isAnimating = false; // Unlock the animation
    }

    private IEnumerator SlideOut()
    {
        isAnimating = true; // Lock the animation

        while (Vector2.Distance(mainPanel.anchoredPosition, mainPanelOffScreenPosition) > 0.1f)
        {
            mainPanel.anchoredPosition = Vector2.Lerp(
                mainPanel.anchoredPosition,
                mainPanelOffScreenPosition,
                Time.deltaTime * slideSpeed
            );

            for (int i = 0; i < slidingPanels.Length; i++)
            {
                slidingPanels[i].anchoredPosition = Vector2.Lerp(
                    slidingPanels[i].anchoredPosition,
                    slidingPanelsOriginalPositions[i],
                    Time.deltaTime * slideSpeed
                );
            }

            yield return null;
        }

        mainPanel.anchoredPosition = mainPanelOffScreenPosition;
        for (int i = 0; i < slidingPanels.Length; i++)
        {
            slidingPanels[i].anchoredPosition = slidingPanelsOriginalPositions[i];
        }

        isAnimating = false; // Unlock the animation
    }

    private void OnDestroy()
    {
        if (toggleButton != null)
        {
            toggleButton.onClick.RemoveListener(TogglePanel);
        }

        // Clean up listeners for the additional toggle buttons to prevent memory leaks
        foreach (Button button in additionalToggleButtons)
        {
            if (button != null)
            {
                button.onClick.RemoveListener(TogglePanel);
            }
        }
    }
}