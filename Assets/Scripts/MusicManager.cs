using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MusicManager : MonoBehaviour
{
    public static MusicManager instance;

    [Header("Audio Sources")]
    public AudioSource musicSource;
    public AudioSource soundSource;  // For sound effects like object arrival and mine-hit

    [Header("Background Music Clips")]
    public AudioClip mainMenuMusic;
    public AudioClip gameplayMusic;
    public AudioClip gameOverMusic;

    [Header("Sound Effects")]
    public AudioClip arrivalSound;
    public AudioClip mineHitSound;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void PlayMainMenuMusic()
    {
        PlayMusic(mainMenuMusic);
    }

    public void PlayGameplayMusic()
    {
        PlayMusic(gameplayMusic);
    }

    public void PlayGameOverMusic()
    {
        PlayMusic(gameOverMusic);
    }

    public void StopMusic()
    {
        if (musicSource.isPlaying)
        {
            musicSource.Stop();
        }
    }

    private void PlayMusic(AudioClip clip)
    {
        if (musicSource != null && clip != null)
        {
            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }
    }

    public void PlayArrivalSound()
    {
        if (soundSource != null && arrivalSound != null)
        {
            soundSource.PlayOneShot(arrivalSound);
        }
    }

    public void PlayMineHitSound()
    {
        if (soundSource != null && mineHitSound != null)
        {
            soundSource.PlayOneShot(mineHitSound);
        }
    }
}