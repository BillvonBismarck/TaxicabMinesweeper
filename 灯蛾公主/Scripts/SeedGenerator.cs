using System.Collections.Generic;
using UnityEngine;
using System;
using System.Text;

public class SeedGenerator : MonoBehaviour
{
    public int width;
    public int height;
    public int numMines;
    public int numObjects;
    public int shapeType;        // 3:三角形, 4:四边形, 6:六边形
    public int distanceMode;     // 0:经典, 1:曼哈顿, 2:切比雪夫
    public int difficulty;       // 0-9
    public string currentSeed;
    private GameManager gameManager;

    private void Awake()
    {
        if (gameManager == null)
        {
            gameManager = FindObjectOfType<GameManager>();
        }
    }

    public string GenerateSeed(
        int width, int height, int shapeType, int distanceMode, int difficulty, int numMines, int numObjects, List<Vector2Int> minePositions)
    {
        // 编码前13位
        StringBuilder sb = new StringBuilder();
        sb.Append(width.ToString("D2"));         // 列数，两位
        sb.Append(height.ToString("D2"));        // 行数，两位
        sb.Append(shapeType);                    // 形状
        sb.Append(distanceMode);                 // 距离模式
        sb.Append(difficulty);                   // 难度
        sb.Append(numMines.ToString("D3"));      // 雷数，三位
        sb.Append(numObjects.ToString("D3"));    // Object数量，三位

        // 每颗雷用6位编码
        foreach (var pos in minePositions)
        {
            sb.Append(pos.x.ToString("D2"));
            sb.Append("0");
            sb.Append(pos.y.ToString("D2"));
            sb.Append("0");
        }

        currentSeed = sb.ToString();
        Debug.Log("Generated Seed: " + currentSeed);
        return currentSeed;
    }

    public void GenerateBoardFromSeed(string seed)
    {
        try
        {
            if (gameManager == null)
            {
                gameManager = FindObjectOfType<GameManager>();
            }
            if (seed.Length < 13)
            {
                Debug.LogError("Seed string too short!");
                return;
            }

            // 解析参数
            int w = int.Parse(seed.Substring(0, 2));
            int h = int.Parse(seed.Substring(2, 2));
            int shape = int.Parse(seed.Substring(4, 1));
            int dist = int.Parse(seed.Substring(5, 1));
            int diff = int.Parse(seed.Substring(6, 1));
            int mines = int.Parse(seed.Substring(7, 3));
            int objs = int.Parse(seed.Substring(10, 3));
            gameManager.width = w;
            gameManager.height = h;
            gameManager.shapeType = (ShapeType)shape;
            gameManager.distanceMode = dist;
            gameManager.difficulty = diff;
            gameManager.numMines = mines;
            gameManager.numObjects = objs;

            // 解析地雷位置
            List<Vector2Int> minePositionsList = new List<Vector2Int>();
            int posCount = (seed.Length - 13) / 6;
            for (int i = 0; i < posCount; i++)
            {
                int baseIdx = 13 + i * 6;
                int x = int.Parse(seed.Substring(baseIdx, 2));
                int y = int.Parse(seed.Substring(baseIdx + 3, 2));
                minePositionsList.Add(new Vector2Int(x, y));
            }

            // 清空旧棋盘
            gameManager.ClearBoard();

            // 重新创建棋盘
            gameManager.CreateGameBoard(gameManager.width, gameManager.height, gameManager.numMines, gameManager.numObjects);

            // 设置 minePositions
            gameManager.minePositions.Clear();
            foreach (var pos in minePositionsList)
            {
                int index = pos.y * gameManager.width + pos.x;
                gameManager.minePositions.Add(index);
            }

            // 调用完整刷新
            gameManager.ResetGameState(true);

            Debug.Log("Seed parsed and board generated from seed!");
        }
        catch (Exception e)
        {
            Debug.LogError("Seed parse failed! " + e.Message);
        }
    }
}