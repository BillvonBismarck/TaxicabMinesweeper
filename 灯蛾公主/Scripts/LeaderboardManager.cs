using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LeaderboardManager : MonoBehaviour {
    public static LeaderboardManager instance;  // Singleton instance

    private const string LeaderboardKey = "Leaderboard";

    [System.Serializable]
    public class LeaderboardEntry {
        public string playerName;
        public int score;

        public LeaderboardEntry(string playerName, int score) {
            this.playerName = playerName;
            this.score = score;
        }
    }

    [System.Serializable]
    public class Leaderboard {
        public List<LeaderboardEntry> entries = new List<LeaderboardEntry>();
    }

    public Leaderboard leaderboardData = new Leaderboard();

    private void Awake() {
        // Implement singleton pattern
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }
    }

    private void Start() {
        LoadLeaderboard();
    }

    public void AddNewScore(int score)
    {
        // Retrieve the User ID from PlayerPrefs, defaulting to "Guest" if not found
        string userId = PlayerPrefs.GetString("UserID", "Guest");
        Debug.Log($"Submitting score for User ID: {userId} with score: {score}");

        // Add the score to the leaderboard
        AddNewScore(userId, score);
    }


    // Method to add a new score with a given player name and score
    public void AddNewScore(string playerName, int score)
    {
        LeaderboardEntry newEntry = new LeaderboardEntry(playerName, score);
        leaderboardData.entries.Add(newEntry);

        // Sort the leaderboard entries by score (highest first)
        leaderboardData.entries.Sort((entry1, entry2) => entry2.score.CompareTo(entry1.score));

        // Save the updated leaderboard
        SaveLeaderboard();
        Debug.Log($"Score added for User ID: {playerName} with score: {score}");
    }

    private void SaveLeaderboard() {
        string jsonData = JsonUtility.ToJson(leaderboardData);
        PlayerPrefs.SetString(LeaderboardKey, jsonData);
        PlayerPrefs.Save();
    }

    private void LoadLeaderboard() {
        if (PlayerPrefs.HasKey(LeaderboardKey)) {
            string jsonData = PlayerPrefs.GetString(LeaderboardKey);
            leaderboardData = JsonUtility.FromJson<Leaderboard>(jsonData);
        }
    }

    public void ClearLeaderboard() {
        PlayerPrefs.DeleteKey(LeaderboardKey);
        leaderboardData = new Leaderboard();
    }

    public List<LeaderboardEntry> GetTopScores(int count = 10){
        return leaderboardData.entries.GetRange(0, Mathf.Min(count, leaderboardData.entries.Count));
    }
}
