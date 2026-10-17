using UnityEngine;
using UnityEngine.UI;

public class LeaderboardUIManager : MonoBehaviour
{
    public static LeaderboardUIManager instance;

    [SerializeField] private Text[] leaderboardTexts;
    [SerializeField] private LeaderboardManager leaderboardManager;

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

    public void DisplayLeaderboard()
    {
        var topScores = leaderboardManager.GetTopScores(leaderboardTexts.Length);

        for (int i = 0; i < leaderboardTexts.Length; i++)
        {
            if (i < topScores.Count)
            {
                leaderboardTexts[i].text = $"{i + 1}. {topScores[i].playerName}: {topScores[i].score}";
            }
            else
            {
                leaderboardTexts[i].text = $"{i + 1}. ---";
            }
        }
    }
}