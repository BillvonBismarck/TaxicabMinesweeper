using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MothQueenDialogueManager : MonoBehaviour
{
    public Text dialogueText;
    public MothQueenReactionManager reactionManager; // Reference to MothQueenReactionManager
    public float typingSpeed = 0.1f; // Speed of the typing effect
    private Coroutine typingCoroutine;
    public AudioClip[] queenVoiceClips; // Array of two voice clips
    private AudioSource soundSource;    // Use soundSource from SettingsManager
    public float queenVoiceVolume = 0.3f; // Default to 30% volume


    
    private void Start()
    {
        dialogueText.text = ""; // Clear dialogue at the start
        soundSource = MusicManager.instance.soundSource;
    }
    public void StartDialogue(string dialogue)
    {
        // Stop any ongoing typing coroutine before starting a new one
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }
        typingCoroutine = StartCoroutine(TypeDialogue(dialogue));
    }
    // Method to start a dialogue with a specified reaction
    public void ShowDialogue(string dialogue, MothQueenReactionManager.ReactionType reaction)
    {
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
        }

        // Change reaction sprite
        reactionManager.ChangeReaction(reaction);
        typingCoroutine = StartCoroutine(TypeDialogue(dialogue));
    }

    private IEnumerator TypeDialogue(string dialogue)
    {
        dialogueText.text = "";
        
        foreach (char letter in dialogue)
        {
            dialogueText.text += letter;

            // Play a short Queen's voice clip for each character typed
            if (soundSource != null && queenVoiceClips.Length > 0)
            {
                soundSource.PlayOneShot(queenVoiceClips[Random.Range(0, queenVoiceClips.Length)], queenVoiceVolume); // Volume scale set to 0.3
            }

            yield return new WaitForSeconds(typingSpeed);
        }
    }

    
}