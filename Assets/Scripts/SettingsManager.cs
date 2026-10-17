using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource soundSource;  

    private float musicVolume = 1f;
    private float soundVolume = 1f;
    public bool isMusicMuted = false;
    public bool isSoundMuted = false;

    void Start()
    {
        UpdateAudio();
    }

    public void ToggleMusic()
    {
        // Toggle the mute state
        isMusicMuted = !isMusicMuted;
        if (musicSource != null)
        {
            musicSource.mute = isMusicMuted;
        }

        Debug.Log("Music toggled: " + (isMusicMuted ? "Muted" : "Unmuted"));
    }

    public void ToggleSound()
    {
        // Toggle the mute state
        isSoundMuted = !isSoundMuted;
        if (soundSource != null)
        {
            soundSource.mute = isSoundMuted;
        }

        Debug.Log("Sound toggled: " + (isSoundMuted ? "Muted" : "Unmuted"));
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = volume;
        if (!isMusicMuted && MusicManager.instance.musicSource != null)
        {
            MusicManager.instance.musicSource.volume = musicVolume;
        }
    }

    public void SetSoundVolume(float volume)
    {
        soundVolume = volume;
        if (!isSoundMuted && MusicManager.instance.soundSource != null)
        {
            MusicManager.instance.soundSource.volume = soundVolume;
        }
    }

    void UpdateAudio()
    {
        if (!isMusicMuted && musicSource != null)
        {
            musicSource.volume = musicVolume;
        }

        if (!isSoundMuted && soundSource != null)
        {
            soundSource.volume = soundVolume;
        }
    }

    // Quit the game
    public void QuitGame()
    {
        Debug.Log("Quit Game button pressed.");
        Application.Quit();
    }
}