using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class PlayerStats {
    public int totalRoundsPlayed;
    public int correctlyFlaggedMines;
    public int totalTilesRevealed;

     // New fields for tracking wins per difficulty
    public int easyWins;
    public int mediumWins;
    public int hardWins;

    // Constructor to initialize the stats
    public PlayerStats() {
        totalRoundsPlayed = 0;
        correctlyFlaggedMines = 0;
        totalTilesRevealed = 0;
        easyWins = 0;
        mediumWins = 0;
        hardWins = 0;
    }
}

public class StatsManager : MonoBehaviour {
    public static StatsManager instance;
    public PlayerStats playerStats;

    private void Awake() {
        if (instance == null) {
            instance = this;
            DontDestroyOnLoad(gameObject);
        } else {
            Destroy(gameObject);
        }

        LoadPlayerStats();
    }

    public void SavePlayerStats() {
        PlayerPrefs.SetInt("TotalRoundsPlayed", playerStats.totalRoundsPlayed);
        PlayerPrefs.SetInt("CorrectlyFlaggedMines", playerStats.correctlyFlaggedMines);
        PlayerPrefs.SetInt("TotalTilesRevealed", playerStats.totalTilesRevealed);
        PlayerPrefs.SetInt("EasyWins", playerStats.easyWins);
        PlayerPrefs.SetInt("MediumWins", playerStats.mediumWins);
        PlayerPrefs.SetInt("HardWins", playerStats.hardWins);
        PlayerPrefs.Save();
    }

    public void LoadPlayerStats() {
        playerStats = new PlayerStats();
        playerStats.totalRoundsPlayed = PlayerPrefs.GetInt("TotalRoundsPlayed", 0);
        playerStats.correctlyFlaggedMines = PlayerPrefs.GetInt("CorrectlyFlaggedMines", 0);
        playerStats.totalTilesRevealed = PlayerPrefs.GetInt("TotalTilesRevealed", 0);
        playerStats.easyWins = PlayerPrefs.GetInt("EasyWins", 0);
        playerStats.mediumWins = PlayerPrefs.GetInt("MediumWins", 0);
        playerStats.hardWins = PlayerPrefs.GetInt("HardWins", 0);
    }

    public void UpdateStats(int flaggedMines, int tilesRevealed) {
        playerStats.totalRoundsPlayed++;
        playerStats.correctlyFlaggedMines += flaggedMines;
        playerStats.totalTilesRevealed += tilesRevealed;
        SavePlayerStats();
    }

    // Method to increment the win count for the specific difficulty
    public void RecordWin(string difficulty) {
        switch (difficulty) {
            case "Easy":
                playerStats.easyWins++;
                break;
            case "Medium":
                playerStats.mediumWins++;
                break;
            case "Hard":
                playerStats.hardWins++;
                break;
        }
        SavePlayerStats();
    }
    public void ResetPlayerStats() {
    playerStats = new PlayerStats(); 
    SavePlayerStats();
    }
}

