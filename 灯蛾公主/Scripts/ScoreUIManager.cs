using UnityEngine;
using UnityEngine.UI;

public class ScoreUIManager : MonoBehaviour
{
    public static ScoreUIManager instance;

    [SerializeField] private Text scoreText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (scoreText == null)
        {
            scoreText = GameObject.Find("ScoreText").GetComponent<Text>();
            if (scoreText == null)
            {
                Debug.LogError("Score Text object not found! Ensure the Text is properly assigned or exists in the scene.");
            }
        }

        // 订阅分数变化事件
        if (ScoreManager.instance != null)
            ScoreManager.instance.OnScoreChanged += UpdateScoreUI;

        // 初始化UI
        UpdateScoreUI(ScoreManager.instance.CurrentScore);
    }

    public void UpdateScoreUI(int score)
    {
        if (scoreText != null)
        {
            scoreText.text = score.ToString();
            Canvas.ForceUpdateCanvases();
        }
        else
        {
            Debug.LogError("Score Text UI is not assigned or missing in the scene.");
        }
    }
}