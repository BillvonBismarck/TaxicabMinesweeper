using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AchievementManager : MonoBehaviour
{
    public static AchievementManager instance;
    public List<Achievement> achievements = new List<Achievement>();

    private void Awake()
    {
        if (instance == null) instance = this;
        else Destroy(gameObject);
        DontDestroyOnLoad(gameObject);

        // 初始化成就（可以读配置/ScriptableObject/直接写死等）
        InitializeAchievements();
    }

    void InitializeAchievements()
    {
        // 示例成就初始化
        achievements.Add(new Achievement("first_win", "第一次胜利", "赢得第一场游戏"));
        achievements.Add(new Achievement("no_mistake", "无失误通关", "一次都没点错雷完成一局"));
        // ...添加更多成就
    }

    public void UnlockAchievement(string id)
    {
        Achievement ach = achievements.Find(a => a.Id == id);
        if (ach != null && !ach.IsUnlocked)
        {
            ach.IsUnlocked = true;
            // 这里可以弹窗/动画/存档
            Debug.Log("解锁成就：" + ach.Name);
            // AchievementUIManager.instance.ShowAchievement(ach); // 可选
            SaveAchievements();
        }
    }

    public bool IsAchievementUnlocked(string id)
    {
        Achievement ach = achievements.Find(a => a.Id == id);
        return ach != null && ach.IsUnlocked;
    }

    void SaveAchievements()
    {
        // PlayerPrefs等方式保存
        foreach (var ach in achievements)
            PlayerPrefs.SetInt("achievement_" + ach.Id, ach.IsUnlocked ? 1 : 0);
        PlayerPrefs.Save();
    }

    void LoadAchievements()
    {
        foreach (var ach in achievements)
            ach.IsUnlocked = PlayerPrefs.GetInt("achievement_" + ach.Id, 0) == 1;
    }
}
