using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class MothQueenEventManager : MonoBehaviour
{
    public static MothQueenEventManager instance;
    public MothQueenDialogueManager dialogueManager;
    public MothQueenReactionManager reactionManager;
    public Timer gameTimer;
    

    private float inactivityTimer = 0f;
    private int playerClicksOnQueen = 0;
    public Button mothQueenButton;  // Button component of Moth Queen

    private float dialogueCooldown = 5f; // Cooldown in seconds
    private float lastDialogueTime = -5f; // Set to -5f to allow dialogue immediately at game start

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

    void Start()
    {
        if (mothQueenButton != null)
        {
            mothQueenButton.onClick.AddListener(OnQueenClicked);
            Debug.Log("Moth Queen Button listener added successfully.");
        }
        else
        {
            Debug.LogWarning("Moth Queen Button not assigned in MothQueenEventManager.");
        }

        TriggerGameStartDialogue("Easy");
    }

    private void Update()
    {
        // Verify GameManager instance is available
        if (GameManager.instance == null)
        {
            Debug.LogWarning("Waiting for GameManager instance...");
            return;
        }
        
        if (!IsPlayerActive())
        {
            inactivityTimer += Time.deltaTime;
        }
        else
        {
            inactivityTimer = 0f;
        }
        
    }

    // Game Start Dialogues
    public void TriggerGameStartDialogue(string difficulty)
    {
        switch (difficulty)
        {
            case "Easy":
                TriggerDialogue("请帮我给家人们找到过夜的好地方吧，小心火灯", MothQueenReactionManager.ReactionType.Common, true);
                break;
            case "Medium":
                TriggerDialogue("大家喜欢暖和的地方，但是千万别让他们看到火光", MothQueenReactionManager.ReactionType.Common, true);
                break;
            case "Hard":
                TriggerDialogue("这真是复杂了，今天的任务很困难啊", MothQueenReactionManager.ReactionType.Common, true);
                break;
            case "Extreme":
                TriggerDialogue("这真是我们该玩的吗！", MothQueenReactionManager.ReactionType.Vigilant, true);
                break;
            default:
                Debug.LogWarning("Unknown difficulty level provided.");
                break;
        }
    }

    // Tile Reveal Reactions (based on revealed number)
    public void ReactToTileReveal(int revealedTileValue)
    {
        switch (revealedTileValue)
        {
            case 0:
                TriggerDialogue("这数字和卵形状相同，这就是起源啊，是吗", MothQueenReactionManager.ReactionType.Common);
                break;
            case 1:
                TriggerDialogue("温暖等级1。要小心四方的火灯啊，就到此为止吧", MothQueenReactionManager.ReactionType.Confused);
                break;
            case 2:
                TriggerRandomDialogue("温度等级2。离火越近，更温暖但是也更危险", "我会发光！在他们被烧成灰之前，是能吸引他们回来的", MothQueenReactionManager.ReactionType.Confused);
                break;
            case 3:
                TriggerDialogue("比较暖和，也不至于离火太近。大家休息的好地方！", MothQueenReactionManager.ReactionType.Happy);
                break;
            case 4:
                TriggerDialogue("我小时候走失在静夜林里，什么光亮都看不见", MothQueenReactionManager.ReactionType.Sad);
                break;
            case 5:
                TriggerDialogue("我想起来了，我们来过这里，很安全！是吧！", MothQueenReactionManager.ReactionType.Happy);
                break;
            case 6:
                TriggerDialogue("有一点饿饿了，你有没有小蛋糕呐", MothQueenReactionManager.ReactionType.Common);
                break;
            case 7:
                TriggerDialogue("7岁时我蜕变成了现在这样，但是好像有人不太喜欢", MothQueenReactionManager.ReactionType.Sad);
                break;
            case 8:
                TriggerDialogue("光法典里说共有10种特殊颜色光，我对其中八种不了解啊", MothQueenReactionManager.ReactionType.Common);
                break;
            case 9:
                TriggerDialogue("真的很远了啊，安全但是真的是很冷啊", MothQueenReactionManager.ReactionType.Confused);
                break;
        }
    }


    // Inactivity Warnings
    private void CheckForInactivity()
    {
        if (inactivityTimer >= 30f && inactivityTimer < 31f)
        {
            TriggerDialogue("你在干吗，你知道两个灯之间曼哈顿距离大于2吧", MothQueenReactionManager.ReactionType.Confused, true);
        }
        else if (inactivityTimer >= 60f && inactivityTimer < 61f)
        {
            TriggerDialogue("还好吗，通过2确定一个灯，来释放灯周围一整圈", MothQueenReactionManager.ReactionType.Confused, true);
        }
        else if (inactivityTimer >= 90f && inactivityTimer < 91f)
        {
            TriggerDialogue("额，你是丢下我走开了是吗", MothQueenReactionManager.ReactionType.Sad, true);
        }
    }

    // Countdown Warnings
    private void CheckForCountdownWarnings()
    {
        if (gameTimer != null && gameTimer.timeRemaining <= 120f && gameTimer.timeRemaining > 119f)
        {
            TriggerDialogue("加油我们可以做到！", MothQueenReactionManager.ReactionType.Happy, true);
        }
        else if (gameTimer != null && gameTimer.timeRemaining <= 60f && gameTimer.timeRemaining > 59f)
        {
            TriggerDialogue("必须加速了哦，快到时间了！", MothQueenReactionManager.ReactionType.Common, true);
        }
        else if (gameTimer != null && gameTimer.timeRemaining <= 30f && gameTimer.timeRemaining > 29f)
        {
            TriggerDialogue("冲刺！冲！冲！", MothQueenReactionManager.ReactionType.Happy, true);
        }
    }

    // Player clicks on Moth Queen
    private void OnQueenClicked()
    {
        playerClicksOnQueen++;
        ScoreManager.instance.DeductScoreForQueenClick(playerClicksOnQueen);

        if (playerClicksOnQueen <= 4)
        {
            TriggerDialogue("咦，被吓到了", MothQueenReactionManager.ReactionType.Common, true);
        }
        else if (playerClicksOnQueen <= 9)
        {
            TriggerDialogue("喂，是还在尝试吓我吗", MothQueenReactionManager.ReactionType.Confused, true);
        }
        else if (playerClicksOnQueen <= 49)
        {
            TriggerDialogue("好啦，还是专心给大家找地方休息吧～谢谢啦", MothQueenReactionManager.ReactionType.Common, true);
        }
        else
        {
            TriggerDialogue("这么无聊的话，下次的茶会一定要来哦awa", MothQueenReactionManager.ReactionType.Common, true);
        }
    }
    public void OnGameLoss(string difficulty)
    {
        switch (difficulty)
        {
            case "Easy":
                TriggerDialogue("大家不要过去！", MothQueenReactionManager.ReactionType.Sad, true);
                break;
            case "Medium":
                TriggerDialogue("那边是火！危险！远离！", MothQueenReactionManager.ReactionType.Sad, true);
                break;
            case "Hard":
                TriggerDialogue("天啊！处处都是危险，我怎么办啊", MothQueenReactionManager.ReactionType.Sad, true);
                break;
        }
    }


    public void OnGameWin(bool allObjectsDestroyed, string difficulty)
    {
        if (allObjectsDestroyed)
        {
            TriggerDialogue("你很会啊！太厉害了！请教我，我也想这么厉害！", MothQueenReactionManager.ReactionType.Happy, true);
        }
        else
        {
            switch (difficulty)
            {
                case "Easy":
                    TriggerDialogue("好耶，大家今天可以睡好觉了！谢谢你", MothQueenReactionManager.ReactionType.Happy, true);
                    break;
                case "Medium":
                    TriggerDialogue("好耶，多亏了你，现在大家能舒舒服服过夜了", MothQueenReactionManager.ReactionType.Happy, true);
                    break;
                case "Hard":
                    TriggerDialogue("好耶，你真棒！我也真棒！我们都是最棒的！", MothQueenReactionManager.ReactionType.Happy, true);
                    break;
            }
        }
    }
    private void CheckForSpecialInput()
    {
        if (Input.GetKeyDown(KeyCode.L) && Input.GetKeyDown(KeyCode.O) && Input.GetKeyDown(KeyCode.V) &&
            Input.GetKeyDown(KeyCode.E) && Input.GetKeyDown(KeyCode.U))
        {
            TriggerDialogue("我也爱你哦", MothQueenReactionManager.ReactionType.Happy, true);
        }
    }

    private void TriggerDialogue(string dialogue, MothQueenReactionManager.ReactionType reaction, bool bypassCooldown = false)
    {
        if (Time.time - lastDialogueTime >= dialogueCooldown || bypassCooldown)
        {
            if (dialogueManager != null && reactionManager != null)
            {
                // Show the dialogue and update the cooldown timer
                dialogueManager.ShowDialogue(dialogue, reaction);
                lastDialogueTime = Time.time;
            }
        }
        else
        {
            Debug.Log("Dialogue on cooldown.");
        }
    }

    private void TriggerRandomDialogue(string dialogue1, string dialogue2, MothQueenReactionManager.ReactionType reaction, bool bypassCooldown = false)
    {
        string selectedDialogue = Random.Range(0, 2) == 0 ? dialogue1 : dialogue2;
        TriggerDialogue(selectedDialogue, reaction);
    }
    private bool IsPlayerActive()
    {
        // This method can be updated to include any specific actions considered as "active play"
        return Input.anyKey || IsTileClicked();
    }

    // Example method that checks for tile clicks to reset inactivity
    public bool IsTileInteractionDetected()
    {
        // Detect if the player clicked a tile or performed an active action
        return Input.GetMouseButtonDown(0); // Example: check for left mouse click
    }
    private bool IsTileClicked()
    {
        // Use GameManager's singleton instance directly
        if (GameManager.instance != null)
        {
            return GameManager.instance.IsTileInteractionDetected();
        }
        else
        {
            Debug.LogWarning("GameManager instance is not available.");
            return false;
        }
    }

}