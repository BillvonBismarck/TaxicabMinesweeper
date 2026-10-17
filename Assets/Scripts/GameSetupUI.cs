using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GameSetupUI : MonoBehaviour
{
    public Button easyButton;
    public Button mediumButton;
    public Button hardButton;
    public Button classicModeButton;
    public Button manhattanModeButton;
    public Button startGameButton;
    public Button squareShapeButton;
    public Button hexShapeButton;
    private ShapeType selectedShape = ShapeType.Square;

    private string selectedDifficulty = null;
    private MineCountMode selectedMode = MineCountMode.ManhattanDistance;

    void Start()
    {
        easyButton.onClick.AddListener(() => SelectDifficulty("Easy"));
        mediumButton.onClick.AddListener(() => SelectDifficulty("Medium"));
        hardButton.onClick.AddListener(() => SelectDifficulty("Hard"));
        classicModeButton.onClick.AddListener(() => SelectMode(MineCountMode.Classic));
        manhattanModeButton.onClick.AddListener(() => SelectMode(MineCountMode.ManhattanDistance));
        startGameButton.onClick.AddListener(() => StartGameWithSelection());
        squareShapeButton.onClick.AddListener(() => SelectShape(ShapeType.Square));
        hexShapeButton.onClick.AddListener(() => SelectShape(ShapeType.Hexagon));

        UpdateUIButtons();
    }

    private void SelectDifficulty(string difficulty)
    {
        selectedDifficulty = difficulty;
        UpdateUIButtons();
    }

    private void SelectMode(MineCountMode mode)
    {
        selectedMode = mode;
        UpdateUIButtons();
    }

    private void UpdateUIButtons()
    {
        // 难度
        easyButton.interactable = selectedDifficulty != "Easy";
        mediumButton.interactable = selectedDifficulty != "Medium";
        hardButton.interactable = selectedDifficulty != "Hard";
        // 模式
        classicModeButton.interactable = selectedMode != MineCountMode.Classic;
        manhattanModeButton.interactable = selectedMode != MineCountMode.ManhattanDistance;
        // 形状高亮与防止重复点击
        squareShapeButton.interactable = selectedShape != ShapeType.Square;
        hexShapeButton.interactable = selectedShape != ShapeType.Hexagon;
        // 可选：高亮选中形状（需配合 UI 颜色或样式）
        Color selectedColor = new Color(0.7f, 0.9f, 1f);
        Color normalColor = Color.white;
        squareShapeButton.GetComponent<Image>().color = selectedShape == ShapeType.Square ? selectedColor : normalColor;
        hexShapeButton.GetComponent<Image>().color = selectedShape == ShapeType.Hexagon ? selectedColor : normalColor;
        // 只有选了难度才能开始
        startGameButton.interactable = selectedDifficulty != null;
    }


    private void StartGameWithSelection()
    {
        GameManager.instance.shapeType = selectedShape;
        GameManager.instance.mineCountMode = selectedMode;
        GameManager.instance.SetDifficulty(selectedDifficulty);
        gameObject.SetActive(false);
    }
    private void SelectShape(ShapeType shape)
    {
        selectedShape = shape;
        UpdateUIButtons(); // 可按需高亮
    }
}