using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Achievement
{
    public string Id;
    public string Name;
    public string Description;
    public bool IsUnlocked;
    public Sprite Icon; // 可选，显示在UI上

    public Achievement(string id, string name, string description, Sprite icon = null)
    {
        Id = id;
        Name = name;
        Description = description;
        IsUnlocked = false;
        Icon = icon;
    }
}