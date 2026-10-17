using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.EventSystems;

public class DebugConsole : MonoBehaviour
{
    [Header("UI Elements")]
    public GameObject consolePanel;
    public TMP_InputField commandInputField;
    public TextMeshProUGUI outputText;
    public ScrollRect outputScrollRect;
    public Button processCommandButton;
    public Button clearOutputButton;

    private bool isConsoleVisible = false;
    private GameManager gameManager;
    private SeedGenerator seedGenerator;
    private Dictionary<string, Action<string[]>> commands;

    public static DebugConsole instance;

    private void Awake()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    void Start()
    {
        // 自动查找UI引用
        if (consolePanel == null) consolePanel = GameObject.Find("DebugConsolePanel");
        if (commandInputField == null) commandInputField = FindObjectOfType<TMP_InputField>();
        if (outputText == null) outputText = FindObjectOfType<TextMeshProUGUI>();
        if (outputScrollRect == null) outputScrollRect = FindObjectOfType<ScrollRect>();
        if (processCommandButton == null) processCommandButton = FindObjectOfType<Button>();

        // 2. 自动查找或在Inspector绑定clearOutputButton
        if (clearOutputButton == null)
        {
            GameObject btnObj = GameObject.Find("ClearOutputButton");
            if (btnObj != null)
                clearOutputButton = btnObj.GetComponent<Button>();
        }

        if (consolePanel != null) consolePanel.SetActive(false);

        if (gameManager == null) gameManager = FindObjectOfType<GameManager>();
        if (seedGenerator == null) seedGenerator = FindObjectOfType<SeedGenerator>();

        commands = new Dictionary<string, Action<string[]>>(StringComparer.OrdinalIgnoreCase)
        {
            { "reveal_board", args => RevealBoard() },
            { "reset_stats", args => ResetStats() },
            { "set_score", args => {
                if (args.Length > 0 && int.TryParse(args[0], out int val)) SetScore(val);
                else AppendOutput("Usage: set_score <number>");
            }},
            { "show_seed", args => ShowSeed() },
            { "generate_seed", args => {
                if (args.Length > 0) GenerateSeed(args[0]);
                else AppendOutput("Usage: generate_seed <seed>");
            }},
            { "add_lives", args => AddExtraLife() },
            { "win", args => WinGame() }, // 新增 win 命令
            { "help", args => ShowHelp() }
        };

        if (processCommandButton != null)
            processCommandButton.onClick.AddListener(() => ProcessCommand(commandInputField.text));

        if (clearOutputButton != null) // 3. 绑定清空按钮事件
            clearOutputButton.onClick.AddListener(ClearOutput);

        if (commandInputField != null)
        {
            commandInputField.onSubmit.AddListener(ProcessCommand);
            commandInputField.onEndEdit.AddListener(OnInputEditEnd);
        }
        else
        {
            Debug.LogWarning("DebugConsole: commandInputField not linked");
        }
    }

    void Update()
    {
        // Shift+T+M 显示/隐藏
        if (Input.GetKey(KeyCode.LeftShift) && Input.GetKey(KeyCode.T) && Input.GetKeyDown(KeyCode.M))
            ToggleConsole();

        if (isConsoleVisible && Input.GetKeyDown(KeyCode.Escape))
            ToggleConsole();
    }

    public void ToggleConsole()
    {
        isConsoleVisible = !isConsoleVisible;
        if (consolePanel != null) consolePanel.SetActive(isConsoleVisible);

        if (isConsoleVisible && commandInputField != null)
        {
            commandInputField.text = "";
            commandInputField.ActivateInputField();
            EventSystem.current.SetSelectedGameObject(commandInputField.gameObject);
        }
    }

    // 兼容onEndEdit，防止误触
    private void OnInputEditEnd(string input)
    {
        if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
            ProcessCommand(input);
    }

    private void ProcessCommand(string input)
    {
        if (string.IsNullOrWhiteSpace(input)) return;
        var parts = input.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
        var cmd = parts[0].ToLower();
        var args = parts.Length > 1 ? parts[1..] : Array.Empty<string>();

        if (commands.ContainsKey(cmd))
            commands[cmd]?.Invoke(args);
        else
            AppendOutput($"Unknown command: {cmd}, type help for all commands.");

        commandInputField.text = "";
        commandInputField.ActivateInputField();
        EventSystem.current.SetSelectedGameObject(commandInputField.gameObject);
    }

    public void AppendOutput(string message)
    {
        if (outputText != null)
        {
            outputText.text += message + "\n";
            Canvas.ForceUpdateCanvases();
            if (outputScrollRect != null)
            {
                outputScrollRect.verticalNormalizedPosition = 0f; // 滚动到底部
            }
        }
        else
        {
            Debug.LogWarning("DebugConsole: Output Text not linked.");
        }
    }

    // ===== Debug命令实现 =====
    private void RevealBoard()
    {
        if (gameManager != null)
        {
            gameManager.RevealBoard();
            AppendOutput("Revealed all tiles.");
        }
        else AppendOutput("GameManager Not Found.");
    }

    private void ResetStats()
    {
        // 示例：假定StatsManager有Reset
        if (StatsManager.instance != null)
        {
            StatsManager.instance.ResetPlayerStats();
            AppendOutput("Stats Resetted.");
        }
        else AppendOutput("StatsManager Not Found");
    }

    private void SetScore(int score)
    {
        if (ScoreManager.instance != null)
        {
            ScoreManager.instance.SetScore(score);
            AppendOutput($"Score set to {score}。");
        }
        else AppendOutput("ScoreManager Not Found。");
    }

    private void AddExtraLife()
    {
        // 这里假定有玩家生命管理器
        AppendOutput("Added Extra Life.");
    }

    private void ShowSeed()
    {
        if (seedGenerator != null)
        {
            string currentSeed = seedGenerator.currentSeed;
            AppendOutput($"Current Seed: {currentSeed}");
        }
        else AppendOutput("SeedGenerator Not Found.");
    }

    private void GenerateSeed(string seed)
    {
        if (seedGenerator != null)
        {
            seedGenerator.GenerateBoardFromSeed(seed);
            AppendOutput($"Generated board with seed: {seed}");
        }
        else AppendOutput("SeedGenerator Not Found。");
    }

    private void ShowHelp()
    {
        AppendOutput("Available Commands: \n" +
            "reveal_board    —— Reveal All tiles on the board.\n" +
            "reset_stats     —— Reset player stats.\n" +
            "set_score <n>   —— Set score to n\n" +
            "show_seed       —— Show the current seed of the board\n" +
            "generate_seed <seed> —— Generate the board with designate seed\n" +
            "add_lives       —— Add one extra life (unknown usage)\n" +
            "win             —— Instantly win the game\n" +  // 新增帮助说明
            "help            —— Show help");
    }
    public void ClearOutput()
    {
        if (outputText != null)
        {
            outputText.text = "";
            Canvas.ForceUpdateCanvases();
            if (outputScrollRect != null)
                outputScrollRect.verticalNormalizedPosition = 1f; // 滚到顶部
        }
    }
    private void WinGame()
    {
        if (gameManager != null)
        {
            gameManager.GameOver(true);
            AppendOutput("You win! (Cheat code used)");
        }
        else
        {
            AppendOutput("GameManager Not Found.");
        }
    }

}