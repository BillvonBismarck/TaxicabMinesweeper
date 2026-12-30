using UnityEngine;
using UnityEngine.UI;

using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    [Header("UI Elements")]
    public InputField userIdInputField;  // Input field for user ID
    public Button startGameButton;           // Reference to the Start Game Button
    public Button leaveGameButton;           // Reference to the Leave Game Button
    public Button forumButton;               // Reference to the Forum Button
    public Button guideButton;    // New Guide Button
    public Button quitButton;     // New Quit Button
    public Button anotherForumButton;

    [Header("UI Panels")]
    public GameObject mainMenuPanel;

    void Start()
    {
        // Add a listener to the Start Game Button
        if (startGameButton != null)
        {
            startGameButton.onClick.AddListener(StartGame);
        }
        else
        {
            Debug.LogError("Start Game button is not assigned.");
        }

        // Add a listener to the Leave Game Button
        if (leaveGameButton != null)
        {
            leaveGameButton.onClick.AddListener(LeaveGame);
        }
        else
        {
            Debug.LogError("Leave Game button is not assigned.");
        }

        // Add a listener to the Forum Button
        if (forumButton != null)
        {
            forumButton.onClick.AddListener(OpenForum);
        }
        else
        {
            Debug.LogError("Forum button is not assigned.");
        }
        guideButton.onClick.AddListener(OpenGuide);
        quitButton.onClick.AddListener(CloseMainMenuPanel);
        anotherForumButton.onClick.AddListener(OpenForum);
        MusicManager.instance.PlayMainMenuMusic();
    }

    // Method to start the game
    public void StartGame()
    {   
        SetUserId();
        // Replace "GameScene" with the name of your game scene
        SceneManager.LoadScene("GameScene");
        Debug.Log("Starting the game...");
    }

    // Method to leave the game
    public void LeaveGame()
    {
        Debug.Log("Exiting the game...");
        Application.Quit();
    }

    // Method to open the forum URL or app
    public void OpenForum()
    {
        string forumUrl = "https://www.taptap.cn/app/725552/topic"; // Replace with the actual forum URL
        Application.OpenURL(forumUrl);
        Debug.Log("Opening forum URL: " + forumUrl);
    }

    // Clean up listeners when the object is destroyed to prevent memory leaks
    void OnDestroy()
    {
        if (startGameButton != null)
        {
            startGameButton.onClick.RemoveListener(StartGame);
        }
        if (leaveGameButton != null)
        {
            leaveGameButton.onClick.RemoveListener(LeaveGame);
        }
        if (forumButton != null)
        {
            forumButton.onClick.RemoveListener(OpenForum);
        }
    }
    public void SetUserId()
    {
        if (userIdInputField != null)
        {
            string userId = userIdInputField.text;

            if (!string.IsNullOrWhiteSpace(userId))
            {
                PlayerPrefs.SetString("UserID", userId);
                PlayerPrefs.Save();
                Debug.Log($"User ID set to: {userId}");
            }
            else
            {
                PlayerPrefs.SetString("UserID", "Guest");
                PlayerPrefs.Save();
                Debug.Log("User ID is empty, setting to 'Guest'.");
            }
        }
    }


    public void OpenGuide()
    {
        Application.OpenURL("https://www.taptap.cn/moment/599687983318174571");  // Link to the guide page
    }

    public void CloseMainMenuPanel()
    {
        if (mainMenuPanel != null)
        {
            mainMenuPanel.SetActive(false); // Close the main menu panel
        }
    }


}