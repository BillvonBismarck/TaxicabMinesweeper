using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class EndGameUIManager : MonoBehaviour
{
    public static EndGameUIManager instance { get; private set; }

    [Header("Panels")]
    public RectTransform winPanel;
    public RectTransform losePanel;

    [Header("Win UI Elements")]
    public Text winTitleText;
    public Text winScoreText;
    public Button winRestartButton;

    [Header("Lose UI Elements")]
    public Text loseTitleText;
    public Text loseScoreText;
    public Button loseRestartButton;

    [Header("Animation")]
    public Vector2 winPanelOffScreenPos = new Vector2(2000, 0);
    public Vector2 losePanelOffScreenPos = new Vector2(-2000, 0);
    public Vector2 panelOnScreenPos = new Vector2(0, 0);
    public float slideDuration = 0.7f;

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
    }

    private void Start()
    {
        // 确保一开始都在屏幕外
        if (winPanel != null) winPanel.anchoredPosition = winPanelOffScreenPos;
        if (losePanel != null) losePanel.anchoredPosition = losePanelOffScreenPos;

        if (winRestartButton != null) winRestartButton.onClick.AddListener(RestartGame);
        if (loseRestartButton != null) loseRestartButton.onClick.AddListener(RestartGame);
    }

    public void HideAllPanels()
    {
        if (winPanel != null) {
            winPanel.anchoredPosition = winPanelOffScreenPos;
            winPanel.gameObject.SetActive(false);
        }
        if (losePanel != null) {
            losePanel.anchoredPosition = losePanelOffScreenPos;
            losePanel.gameObject.SetActive(false);
        }
    }

    public void ShowEndGamePanel(bool isWin)
    {
        if (isWin)
        {
            if (losePanel != null)
            {
                losePanel.anchoredPosition = losePanelOffScreenPos;
                losePanel.gameObject.SetActive(false);
            }
            if (winPanel != null)
            {
                winPanel.anchoredPosition = winPanelOffScreenPos;
                winPanel.gameObject.SetActive(true);
                // ...设置文本...
                StartCoroutine(SlidePanel(winPanel, winPanelOffScreenPos, panelOnScreenPos, slideDuration));
            }
        }
        else
        {
            if (winPanel != null)
            {
                winPanel.anchoredPosition = winPanelOffScreenPos;
                winPanel.gameObject.SetActive(false);
            }
            if (losePanel != null)
            {
                losePanel.anchoredPosition = losePanelOffScreenPos;  // 关键：每次都重置位置
                losePanel.gameObject.SetActive(true);                // 关键：别让面板失活再动画
                // ...设置文本...
                StartCoroutine(SlidePanel(losePanel, losePanelOffScreenPos, panelOnScreenPos, slideDuration));
            }
        }
    }

    public void RestartGame()
    {
        HideAllPanels();
    }

    // ----------- 补充缺失的协程代码 -----------
    private IEnumerator SlidePanel(RectTransform panel, Vector2 from, Vector2 to, float duration)
    {
        float elapsed = 0;
        panel.anchoredPosition = from;
        panel.gameObject.SetActive(true);
        while (elapsed < duration)
        {
            panel.anchoredPosition = Vector2.Lerp(from, to, elapsed / duration);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        panel.anchoredPosition = to;
    }
}