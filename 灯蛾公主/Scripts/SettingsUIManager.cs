using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsUIManager : MonoBehaviour
{
    [Header("UI Elements")]
    public Image musicButtonImage;
    public Image soundButtonImage;
    public Slider musicVolumeSlider;
    public Slider soundVolumeSlider;

    public Button quitGameButton;       // Button to quit the game
    public Button toggleMusicButton;    // Button to toggle music
    public Button toggleSoundButton;    // Button to toggle sound
    public GameObject settingsPanel;    // Settings panel GameObject

    [Header("Button Sprites")]
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;
    public Sprite soundOnSprite;
    public Sprite soundOffSprite;

    private SettingsManager settingsManager;

    void Start()
    {
        // Lazy initialization of settingsManager if not assigned in the Inspector
        if (settingsManager == null)
        {
            settingsManager = FindObjectOfType<SettingsManager>();
            if (settingsManager == null)
            {
                Debug.LogError("SettingsManager could not be found. Make sure it exists in the scene.");
                return;
            }
        }

        // Initialize slider values and button states
        musicVolumeSlider.value = settingsManager.isMusicMuted ? 0f : 1f;
        soundVolumeSlider.value = settingsManager.isSoundMuted ? 0f : 1f;
        UpdateButtonSprites();  // Update button icons initially

        // Add listeners for sliders and buttons
        musicVolumeSlider.onValueChanged.AddListener((volume) => 
        {
            Debug.Log("Music volume slider value changed to: " + volume);
            settingsManager.SetMusicVolume(volume);
        });
        soundVolumeSlider.onValueChanged.AddListener((volume) => 
        {
            Debug.Log("Sound volume slider value changed to: " + volume);
            settingsManager.SetSoundVolume(volume);
        });


        if (quitGameButton != null)
        {
            quitGameButton.onClick.AddListener(() =>
            {
                Debug.Log("Quit game button pressed.");
                settingsManager.QuitGame();
            });
        }

        if (toggleMusicButton != null)
        {
            toggleMusicButton.onClick.AddListener(() =>
            {
                Debug.Log("Music toggle button pressed.");
                ToggleMusicButton();
            });
        }

        if (toggleSoundButton != null)
        {
            toggleSoundButton.onClick.AddListener(() =>
            {
                Debug.Log("Sound toggle button pressed.");
                ToggleSoundButton();
            });
        }
    }



    // Update the music button sprite based on current mute status
    public void ToggleMusicButton()
    {
        if (settingsManager == null)
        {
            Debug.LogError("SettingsManager is not assigned or found. Cannot toggle music.");
            return;
        }

        Debug.Log("Toggling music state.");
        settingsManager.ToggleMusic();
        UpdateMusicButtonSprite();
    }

    // Update the sound button sprite based on current mute status
    public void ToggleSoundButton()
    {
        if (settingsManager == null)
        {
            Debug.LogError("SettingsManager is not assigned or found. Cannot toggle sound.");
            return;
        }

        Debug.Log("Toggling sound state.");
        settingsManager.ToggleSound();
        UpdateSoundButtonSprite();
    }

    void UpdateMusicButtonSprite()
    {
        if (musicButtonImage != null)
        {
            musicButtonImage.sprite = settingsManager != null && settingsManager.isMusicMuted ? musicOffSprite : musicOnSprite;
        }
        else
        {
            Debug.LogError("Music Button Image is missing.");
        }
    }

    void UpdateSoundButtonSprite()
    {
        if (soundButtonImage != null)
        {
            soundButtonImage.sprite = settingsManager != null && settingsManager.isSoundMuted ? soundOffSprite : soundOnSprite;
        }
        else
        {
            Debug.LogError("Sound Button Image is missing.");
        }
    }

    // Update the button sprite based on current mute status for both buttons
    void UpdateButtonSprites()
    {
        UpdateMusicButtonSprite();
        UpdateSoundButtonSprite();
    }
}