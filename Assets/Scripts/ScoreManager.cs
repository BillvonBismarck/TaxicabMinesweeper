using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance { get; private set; }

    public int CurrentScore { get; private set; }
    public int TotalTiles { get; private set; }
    public int CorrectlyFlaggedMines { get; private set; }
    public int RemainingMines { get; private set; }

    public event Action<int> OnScoreChanged;

    // 常量分数
    private const int TileRevealScore = 10;
    private const int MinePenalty = 1000;
    private const int CorrectFlagBonus = 1000;
    private const int IncorrectFlagPenalty = 1000;

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void InitializeScore(int totalTilesCount, int initialMines)
    {
        TotalTiles = totalTilesCount;
        CorrectlyFlaggedMines = 0;
        RemainingMines = initialMines;
        // 基础分：格子数量乘10，减去总雷数乘50
        CurrentScore = TotalTiles * 10 - initialMines * 50;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void AddScoreForTileReveal(int mineCount)
    {
        int addScore = 0;
        switch (mineCount)
        {
            case 1:
                addScore = 200; break;
            case 2:
            case 3:
                addScore = 50; break;
            case 4:
            case 5:
                addScore = 30; break;
            case 6:
            case 7:
            case 8:
            case 9:
                addScore = 20; break;
            default:
                addScore = 0; break;
        }
        CurrentScore += addScore;
        OnScoreChanged?.Invoke(CurrentScore);
    }
    public void AddScoreForFlag(bool isCorrect)
    {
        if (isCorrect)
        {
            CurrentScore += CorrectFlagBonus;
            CorrectlyFlaggedMines++;
        }
        else
        {
            CurrentScore -= IncorrectFlagPenalty;
        }
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void PenalizeForMine()
    {
        CurrentScore -= MinePenalty;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void SetScore(int newScore)
    {
        CurrentScore = newScore;
        OnScoreChanged?.Invoke(CurrentScore);
        Debug.Log($"Score manually set to: {CurrentScore}");
    }

    public void ResetScore()
    {
        CurrentScore = 0;
        CorrectlyFlaggedMines = 0;
        RemainingMines = 0;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void CalculateFinalScore(int correctlyFlagged, int incorrectlyFlagged, int unflagged, int minesRevealed)
    {
        CurrentScore += correctlyFlagged * CorrectFlagBonus;
        CurrentScore -= incorrectlyFlagged * IncorrectFlagPenalty;
        CurrentScore -= minesRevealed * MinePenalty;
        CurrentScore -= unflagged * IncorrectFlagPenalty;
        OnScoreChanged?.Invoke(CurrentScore);
    }

    public void UpdateMineCount(int delta)
    {
        RemainingMines += delta;
    }
    public void DeductScoreForQueenClick(int clickCount)
    {
        CurrentScore -= clickCount;
        OnScoreChanged?.Invoke(CurrentScore);
    }
}