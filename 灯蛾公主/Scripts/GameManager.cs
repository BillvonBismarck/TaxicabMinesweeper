using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;  // For reloading the scene

  public enum MineCountMode
  {
      ManhattanDistance,
      Classic
  }
public enum ShapeType { Square = 4, Hexagon = 6 }

public class GameManager : MonoBehaviour
{

  [SerializeField] private Transform tilePrefab;
  [SerializeField] private Transform gameHolder;
  [SerializeField] private Text remainingMinesText;

  public HashSet<int> minePositions = new HashSet<int>();
  public List<Tile> tiles = new();
  public Button regenerateButton;
  public Button revealButton;
  public MineGenerator mineGenerator;
  public SeedGenerator seedGenerator;
  public MothQueenEventManager mothQueenEventManager;
  private string currentSeed;
  public int objectsArrivedCount = 0; // 新增：记录已到达的object数量

  public bool isGameOver = false;
  private bool hasMovedAllObjectsToTile = false;


  public int width;
  public int height;
  public int numMines;
  public int numObjects;
  public int remainingMines;
  public int distanceMode = 1;   // 可以根据实际难度/设置动态赋值
  public int difficulty = 2;     // 0-9, 可与 currentDifficulty 关联
  public string currentDifficulty; // Track the current difficulty level
  public Timer timerScript;
  public float countdownDuration = 120f; // Default duration

  private readonly float tileSize = 0.425f;

  public CircularMovement objectPrefab; // Prefab for the object that will move to the tile
  public float moveSpeed = 5f; // Speed of movement toward the target tile
  private List<CircularMovement> movingObjects = new List<CircularMovement>();
  public float objectSpawnDelay = 0.1f; // Delay between spawning each object
  public ObjectCounter objectCounter;
  public MineCountMode mineCountMode = MineCountMode.ManhattanDistance;
  public ShapeType shapeType = ShapeType.Square; // 默认四边形


  public static GameManager instance { get; private set; }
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
  // Start is called before the first frame update

  void Start()
  {
    seedGenerator = FindObjectOfType<SeedGenerator>();
    mineGenerator = FindObjectOfType<MineGenerator>();
    mothQueenEventManager = FindObjectOfType<MothQueenEventManager>();

    // ...其他初始化...

    regenerateButton.onClick.AddListener(RegenerateBoard);

    if (revealButton != null)
    {
      revealButton.onClick.AddListener(RevealBoard);
    }
    LeaderboardUIManager.instance.DisplayLeaderboard();

    // 最后再重置游戏状态
    ResetGameState();
  }

  public void CreateGameBoard(int width, int height, int numMines, int numObjects)
  {
    this.width = width;
    this.height = height;
    this.numMines = numMines;
    this.numObjects = numObjects;
    StartCoroutine(CreateMovingObjectsWithDelay(numObjects));
    for (int row = 0; row < height; row++)
    {
      for (int col = 0; col < width; col++)
      {
        Transform tileTransform = Instantiate(tilePrefab);
        tileTransform.SetParent(gameHolder, false);

        Vector2 pos;
        if (shapeType == ShapeType.Square)
        {
          float xIndex = col - ((width - 1) / 2.0f);
          float yIndex = row - ((height - 1) / 2.0f);
          pos = new Vector2(xIndex * tileSize, yIndex * tileSize);
        }
        else
        { // Hexagon
          float hexHeight = tileSize * 0.866f; // sqrt(3)/2
          float x = (col + 0.5f * (row % 2)) * tileSize - ((width - 1) / 2.0f * tileSize);
          float y = row * hexHeight - ((height - 1) / 2.0f * hexHeight);
          pos = new Vector2(x, y);
        }
        tileTransform.localPosition = pos;

        Tile tile = tileTransform.GetComponent<Tile>();
        tiles.Add(tile);
        tile.gameManager = this;
      }
    }
  }
  public void ResetGameState(bool useMinePositionsFromSeed = false)
  {
    isGameOver = false;
    int totalTiles = width * height;
    ScoreManager.instance.InitializeScore(totalTiles, numMines);
    ScoreManager.instance.ResetScore();
    StatsManager.instance.playerStats.correctlyFlaggedMines = 0;
    StatsManager.instance.SavePlayerStats();
    remainingMines = numMines;
    MusicManager.instance.StopMusic();
    MusicManager.instance.PlayGameplayMusic();

    if (!useMinePositionsFromSeed)
    {
      minePositions.Clear();
      // Use MineGenerator to place mines
      bool success = mineGenerator.GenerateMines(minePositions, width, height, numMines);
      if (!success)
      {
        Debug.LogError("Failed to generate minefield!");
        return;
      }
    }
    // 生成种子（只在非种子生成时才需要生成）
    if (!useMinePositionsFromSeed)
    {
      List<Vector2Int> mineList = minePositions.Select(idx => new Vector2Int(idx % width, idx / width)).ToList();
      currentSeed = seedGenerator.GenerateSeed(width, height, (int)shapeType, distanceMode, difficulty, numMines, numObjects, mineList);
      Debug.Log($"New round started with seed: {currentSeed}");
    }

    // Assign mines to tiles
    foreach (var tile in tiles)
    {
      tile.isMine = false;
    }
    foreach (int minePos in minePositions)
    {
      tiles[minePos].isMine = true;
    }

    // Set mine distances for each tile
    for (int i = 0; i < tiles.Count; i++)
    {
      if (mineCountMode == MineCountMode.ManhattanDistance)
        tiles[i].mineCount = CalculateDistanceToMine(i);
      else
        tiles[i].mineCount = CalculateClassicMineCount(i);
    }

    SetRemainingMines(numMines);
    mothQueenEventManager.TriggerGameStartDialogue(currentDifficulty);
    hasMovedAllObjectsToTile = false;

    // 游戏开始时统一刷新所有Tile的样式
    foreach (var tile in tiles)
    {
        tile.shapeType = shapeType;
        tile.SetShapeSprites();
    }
  }

  public int CalculateDistanceToMine(int location)
  {
    int row = location / width;
    int col = location % width;

    int minDistance = int.MaxValue;

    // Loop through all the tiles to find the nearest mine
    for (int i = 0; i < tiles.Count; i++)
    {
      if (tiles[i].isMine)
      {
        int mineRow = i / width;
        int mineCol = i % width;

        // Calculate taxicab distance
        int distance = Mathf.Abs(mineRow - row) + Mathf.Abs(mineCol - col);

        // Keep track of the minimum distance
        if (distance < minDistance)
        {
          minDistance = distance;
        }
      }
    }
    return minDistance;
  }
  public int CalculateClassicMineCount(int location)
  {
    int count = 0;
    foreach (int neighbor in GetNeighbours(location))
    {
      if (tiles[neighbor].isMine)
        count++;
    }
    return count;
  }

  // Given a position, return the positions of all neighbours.
  private List<int> GetNeighbours(int pos) {
    List<int> neighbours = new();
    int row = pos / width;
    int col = pos % width;

    if (shapeType == ShapeType.Square) {
        // 四边形邻居算法
        if (row < (height - 1)) {
            neighbours.Add(pos + width); // North
            if (col > 0) {
                neighbours.Add(pos + width - 1); // North-West
            }
            if (col < (width - 1)) {
                neighbours.Add(pos + width + 1); // North-East
            }
        }
        if (col > 0) {
            neighbours.Add(pos - 1); // West
        }
        if (col < (width - 1)) {
            neighbours.Add(pos + 1); // East
        }
        if (row > 0) {
            neighbours.Add(pos - width); // South
            if (col > 0) {
                neighbours.Add(pos - width - 1); // South-West
            }
            if (col < (width - 1)) {
                neighbours.Add(pos - width + 1); // South-East
            }
        }
    }
    else if (shapeType == ShapeType.Hexagon) {
        int[,] offsets;
        if (row % 2 == 0) {
            offsets = new int[,] {
                { -1, -1 }, { -1, 0 }, { 0, -1 }, {0, 1}, {1, -1}, {1, 0}
            };
        }
        else {
            offsets = new int[,] {
                { -1, 0 }, { -1, 1 }, { 0, -1 }, {0, 1}, {1, 0}, {1, 1}
            };
        }
        for (int i = 0; i < 6; i++) {
            int nRow = row + offsets[i, 0];
            int nCol = col + offsets[i, 1];
            if (nRow >= 0 && nRow < height && nCol >= 0 && nCol < width) {
                neighbours.Add(nRow * width + nCol);
            }
        }
    }
    return neighbours;
  }

  public void ClickNeighbours(Tile tile)
  {
    int location = tiles.IndexOf(tile);
    foreach (int pos in GetNeighbours(location))
    {
      tiles[pos].ClickedTile();
    }
  }
  public event Action<bool> OnGameOver;
  public void GameOver(bool isWin)
  {
    if (isGameOver) return;
    isGameOver = true;
    timerScript?.StopCountdown();

    int totalTiles = width * height;

    // Get correctly flagged mines from StatsManager
    int correctlyFlaggedMines = StatsManager.instance.playerStats.correctlyFlaggedMines;

    // Get remaining mines from ScoreManager
    int remainingMines = ScoreManager.instance.RemainingMines;

    LeaderboardManager.instance.AddNewScore(ScoreManager.instance.CurrentScore);
    bool allObjectsDestroyed = AreAllObjectsDestroyed();
    ScoreManager.instance.CalculateFinalScore(correctlyFlaggedMines, remainingMines - correctlyFlaggedMines, remainingMines, 0);

    if (EndGameUIManager.instance != null)
    {
      EndGameUIManager.instance.ShowEndGamePanel(isWin);
    }
    LeaderboardManager.instance.AddNewScore(ScoreManager.instance.CurrentScore);

    // Disable clicks on all mines and show game over state
    foreach (Tile tile in tiles)
    {
      tile.SetGameOverState(); // Custom method to block interactions
    }

    if (LeaderboardManager.instance != null)
    {
      LeaderboardManager.instance.AddNewScore(ScoreManager.instance.CurrentScore);
    }

    if (isWin)
    {
      MothQueenEventManager.instance.OnGameWin(allObjectsDestroyed, GetDifficultyLevel());
    }
    else
    {
      MothQueenEventManager.instance.OnGameLoss(GetDifficultyLevel());
    }

    Debug.Log("Game Over - Timer Stopped, Leaderboard Updated");
    LeaderboardUIManager.instance.DisplayLeaderboard();
    if (!isWin)
    {
      MusicManager.instance.PlayGameOverMusic(); // Play game over music
    }
    if (isWin)
    {
      StatsManager.instance.RecordWin(currentDifficulty);
    }
    OnGameOver?.Invoke(isWin);

  }

  public void CheckGameOver()
  {
    if (isGameOver) return; // 游戏已结束，不再判定

    if (AreAllObjectsDestroyed())
    {
      Debug.Log("Winner!");
      GameOver(true); // Triggers win condition
    }
  }
  public void ExpandIfFlagged(Tile tile)
  {
    int location = tiles.IndexOf(tile);
    // Get the number of flags.
    int flag_count = 0;
    foreach (int pos in GetNeighbours(location))
    {
      if (tiles[pos].flagged)
      {
        flag_count++;
      }
    }
    // If we have the right number click surrounding tiles.
    if (flag_count == tile.mineCount)
    {
      // Clicking a flag does nothing so this is safe.
      ClickNeighbours(tile);
    }
  }
  public void RegenerateBoard()
  {
    foreach (Tile tile in tiles)
    {
      Destroy(tile.gameObject);  // Destroy existing tiles
    }
    tiles.Clear();

    // Recreate the game board with the same width, height, and number of mines
    CreateGameBoard(width, height, numMines, numObjects);
    ResetGameState();  // Reset the game state
    timerScript.StartCountdown(countdownDuration);
  }

  public void RevealBoard()
  {
    foreach (Tile tile in tiles)
    {
      tile.RevealTile();  // Reveal each tile
    }
  }
  public void SetDifficulty(string difficultyName)
  {

    ClearBoard();

    switch (difficultyName)
    {
      case "Easy":
        CreateGameBoard(9, 9, 6, 30);
        countdownDuration = 180f;
        distanceMode = 0;
        difficulty = 1;
        break;
      case "Medium":
        CreateGameBoard(16, 16, 14, 50);
        countdownDuration = 360f;
        distanceMode = 1;
        difficulty = 5;
        break;
      case "Hard":
        CreateGameBoard(25, 16, 23, 70);
        countdownDuration = 480f;
        distanceMode = 2;
        difficulty = 8;
        break;
    }
    currentDifficulty = difficultyName;
    ResetGameState();

    // Start the countdown
    if (timerScript != null)
    {
      timerScript.StartCountdown(countdownDuration);
      timerScript.OnTimerEnded += HandleTimerEnded;
    }
    objectCounter.ResetCount();
  }
  public void ClearBoard()
  {
    foreach (Tile tile in tiles)
    {
      Destroy(tile.gameObject);
    }

    tiles.Clear();
  }


  public int GetRemainingMines()
  {
    return remainingMines;
  }
  private void UpdateRemainingMines()
  {
    remainingMinesText.text = remainingMines.ToString();
    Canvas.ForceUpdateCanvases();
  }

  public void SetRemainingMines(int totalMines)
  {
    remainingMines = totalMines;  // Set the initial number of mines
    UpdateRemainingMines();
  }

  public void ChangeRemainingMines(int change)
  {
    remainingMines += change;
    UpdateRemainingMines();
  }

  // Helper function to get column label (A, B, C, etc.)
  private string GetColumnLabel(int col)
  {
    return ((char)('A' + col)).ToString();  // Convert column index to letter (A, B, C, ...)
  }

  // Helper function to get row label (1, 2, 3, etc.)
  private string GetRowLabel(int row)
  {
    return (row + 1).ToString();  // Convert row index to number (1-based)
  }
  void DisplayPlayerStats()
  {
    Debug.Log("Total Rounds Played: " + StatsManager.instance.playerStats.totalRoundsPlayed);
    Debug.Log("Correctly Flagged Mines: " + StatsManager.instance.playerStats.correctlyFlaggedMines);
    Debug.Log("Total Tiles Revealed: " + StatsManager.instance.playerStats.totalTilesRevealed);
  }
  public void EndRound()
  {
    // Calculate the total number of tiles on the board (based on grid size)
    int totalTiles = width * height;

    // Get correctly flagged mines from StatsManager
    int correctlyFlaggedMines = StatsManager.instance.playerStats.correctlyFlaggedMines;

    // Get remaining mines from ScoreManager (assuming this is correctly tracked)
    int remainingMines = ScoreManager.instance.RemainingMines;

    // Show lose panel
    GameOver(false);
  }

  // Method to move the object to a tile's position
  private void CreateMovingObjects(int count)
  {
    // Clear any existing objects
    foreach (var obj in movingObjects)
    {
      Destroy(obj.gameObject);
    }
    movingObjects.Clear();

    // Instantiate the specified number of objects
    for (int i = 0; i < count; i++)
    {
      CircularMovement movingObject = Instantiate(objectPrefab, objectPrefab.transform.position, Quaternion.identity);
      movingObjects.Add(movingObject);
    }
  }

  public void MoveObjectToTile(Vector2 tilePosition, Tile targetTile)
  {
    if (movingObjects.Count > 0 && targetTile != null)
    {
      // Use the first available object to move to the target tile
      CircularMovement movingObject = movingObjects[0];
      movingObjects.RemoveAt(0); // Remove it from the list as it's now in use

      // Move the object towards the tile
      movingObject.MoveToTarget(tilePosition, targetTile, moveSpeed);
    }
  }
  private IEnumerator CreateMovingObjectsWithDelay(int count)
  {
    // Clear any existing objects
    foreach (var obj in movingObjects)
    {
      Destroy(obj.gameObject);
      objectCounter.DecrementCount();
    }
    movingObjects.Clear();

    // Instantiate objects with delay
    for (int i = 0; i < count; i++)
    {
      CircularMovement movingObject = Instantiate(objectPrefab, objectPrefab.transform.position, Quaternion.identity);
      movingObjects.Add(movingObject);
      objectCounter.IncrementCount();
      yield return new WaitForSeconds(objectSpawnDelay);
    }

    // Re-enable buttons after all objects are spawned
    regenerateButton.interactable = true;
  }
  private string GetDifficultyLevel()
  {
    // Return the current game difficulty as a string (Easy, Medium, or Hard)
    return currentDifficulty;
  }
  private bool AreAllObjectsDestroyed()
  {
    // Check if any CircularMovement objects remain in the movingObjects list
    return movingObjects.Count == 0;
  }

  private void HandleTimerEnded()
  {
    GameOver(false); // Player loses when timer ends
  }
  public bool IsTileInteractionDetected()
  {
    return Input.GetMouseButtonDown(0); // Detect mouse click
  }
  public void MoveAllObjectsToTile(Tile targetTile)
  {
    if (hasMovedAllObjectsToTile) return;

    hasMovedAllObjectsToTile = true;

    Vector2 targetPosition = targetTile.transform.position;
    foreach (var obj in new List<CircularMovement>(movingObjects))
    {
      obj.MoveToTarget(targetPosition, null, moveSpeed, false);
    }
    movingObjects.Clear();
  }
}

