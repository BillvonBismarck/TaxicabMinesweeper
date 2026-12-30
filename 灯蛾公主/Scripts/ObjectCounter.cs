using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;


public class ObjectCounter : MonoBehaviour
{
    public Text objectCountText;
    private int objectCount = 0;

    void Start()
    {
        UpdateObjectCountText();
    }

    // Method to increment the counter when a new object is added
    public void IncrementCount()
    {
        objectCount++;
        UpdateObjectCountText();
    }

    // Method to decrement the counter when an object is destroyed
    public void DecrementCount()
    {
        objectCount = Mathf.Max(0, objectCount - 1); // Ensure count doesn't go below zero
        UpdateObjectCountText();
    }

    // Method to update the TMP text (if assigned)
    private void UpdateObjectCountText()
    {
        if (objectCountText != null)
        {
            objectCountText.text = objectCount.ToString();
        }
    }

    // Method to get the current count
    public int GetObjectCount()
    {
        return objectCount;
    }
    public void ResetCount()
    {
        objectCount = 0;
        UpdateObjectCountText();
    }
}