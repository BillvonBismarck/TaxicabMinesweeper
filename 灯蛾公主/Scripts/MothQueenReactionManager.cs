using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MothQueenReactionManager : MonoBehaviour
{
    public Image mothQueenImage; // Reference to the Image component of the Moth Queen button
    public List<Sprite> reactionSprites; // List of sprites in order: [Common, Confused, Happy, Sad, Vigilant]

    // Enum to reference each sprite by name
    public enum ReactionType { Common, Confused, Happy, Sad, Vigilant }

    // Method to change sprite based on ReactionType
    public void ChangeReaction(ReactionType reaction)
    {
        if (mothQueenImage != null && (int)reaction < reactionSprites.Count)
        {
            mothQueenImage.sprite = reactionSprites[(int)reaction];
        }
        else
        {
            Debug.LogWarning("Invalid reaction or missing Image component.");
        }
    }
}