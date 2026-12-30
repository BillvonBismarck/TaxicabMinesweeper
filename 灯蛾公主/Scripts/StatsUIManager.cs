using UnityEngine;
using UnityEngine.UI;

public class StatsUIManager : MonoBehaviour
{
    [SerializeField] private Text roundsPlayedText;
    [SerializeField] private Text flaggedMinesText;
    [SerializeField] private Text tilesRevealedText;

    [SerializeField] private Text easyWinsText;
    [SerializeField] private Text mediumWinsText;
    [SerializeField] private Text hardWinsText;

    public void OnEnable()
    {
        UpdateStatsUI();
    }

    public void UpdateStatsUI()
    {
        if (StatsManager.instance != null)
        {
            roundsPlayedText.text = "游玩次数: " + StatsManager.instance.playerStats.totalRoundsPlayed;
            flaggedMinesText.text = "正确插旗数: " + StatsManager.instance.playerStats.correctlyFlaggedMines;
            tilesRevealedText.text = "格子点击次数: " + StatsManager.instance.playerStats.totalTilesRevealed;
            easyWinsText.text = "简单模式胜利次数: " + StatsManager.instance.playerStats.easyWins;
            mediumWinsText.text = "中等模式胜利次数:: " + StatsManager.instance.playerStats.mediumWins;
            hardWinsText.text = "困难模式胜利次数:: " + StatsManager.instance.playerStats.hardWins;
        }
    }
}