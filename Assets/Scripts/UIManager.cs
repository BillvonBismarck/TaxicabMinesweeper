using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance { get; private set; }

    [Header("UI Panels")]
    public GameObject settingsPanel;
    public GameObject leaderboardPanel;
    public GameObject statsPanel;

    [Header("Toggle Buttons")]
    public Button toggleSettingsButton;
    public Button toggleLeaderboardButton;
    public Button toggleStatsButton;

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

    private void Start()
    {
        HideAllPanels();

        if (toggleSettingsButton != null)
            toggleSettingsButton.onClick.AddListener(() => TogglePanel(settingsPanel));
        if (toggleLeaderboardButton != null)
            toggleLeaderboardButton.onClick.AddListener(() => TogglePanel(leaderboardPanel));
        if (toggleStatsButton != null)
            toggleStatsButton.onClick.AddListener(() => TogglePanel(statsPanel));
    }

    public void TogglePanel(GameObject panel)
    {
        if (panel == null) return;

        bool isActive = panel.activeSelf;
        HideAllPanels();
        if (!isActive)
            panel.SetActive(true);
    }

    public void HideAllPanels()
    {
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (leaderboardPanel != null) leaderboardPanel.SetActive(false);
        if (statsPanel != null) statsPanel.SetActive(false);
    }

    public bool IsAnyPanelOpen()
    {
        return (settingsPanel != null && settingsPanel.activeSelf)
            || (leaderboardPanel != null && leaderboardPanel.activeSelf)
            || (statsPanel != null && statsPanel.activeSelf);
    }

    // Example: Called by ScoreManager.OnScoreChanged
    public void UpdateScoreUI(int score)
    {
        var scoreUI = FindObjectOfType<ScoreUIManager>();
        if (scoreUI != null)
        {
            scoreUI.UpdateScoreUI(score);
        }
    }
}