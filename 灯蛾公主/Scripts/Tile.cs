using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
public class Tile : MonoBehaviour
{
    [Header("Tile Sprites")]
    [SerializeField] private Sprite unclickedTile;
    [SerializeField] private Sprite flaggedTile;
    [SerializeField] private List<Sprite> clickedTiles;
    [SerializeField] private Sprite unclickedTileHex;
    [SerializeField] private Sprite flaggedTileHex;
    [SerializeField] private List<Sprite> clickedTilesHex;

    [SerializeField] private Sprite mineTile;
    [SerializeField] private Sprite mineWrongTile;
    [SerializeField] private Sprite mineHitTile;

    // Square 相关地雷资源
    [SerializeField] private Sprite mineTileSquare;
    [SerializeField] private Sprite mineWrongTileSquare;
    [SerializeField] private Sprite mineHitTileSquare;

    // Hexagon 相关地雷资源
    [SerializeField] private Sprite mineTileHex;
    [SerializeField] private Sprite mineWrongTileHex;
    [SerializeField] private Sprite mineHitTileHex;
    [SerializeField] private List<Sprite> randomSprites; // Four sprites to be chosen randomly when clicked again
    [SerializeField] private List<Sprite> presetSprites; // Preset sprites that correspond to each random sprite

    [Header("GM set via code")]
    public GameManager gameManager;

    // 修复 shapeType 未声明
    public ShapeType shapeType;

    // Square 相关资源声明
    [SerializeField] private Sprite unclickedTileSquare;
    [SerializeField] private Sprite flaggedTileSquare;
    [SerializeField] private List<Sprite> clickedTilesSquare;

    private SpriteRenderer spriteRenderer;
    public bool flagged = false;
    public bool active = true;
    public bool isMine = false;
    public int mineCount = 0;
    private bool isInteracted = false; // Tracks if the object has already interacted with this tile
    private int selectedRandomIndex = -1; // Stores the index of the selected random sprite
    private bool isInteractionLocked = false;
    private bool isGameOver = false; // New field to track if the game is over

    void Awake()
    {
        // This should always exist due to the RequireComponent helper.
        spriteRenderer = GetComponent<SpriteRenderer>();
        shapeType = gameManager.shapeType;
        SetShapeSprites();
    }

    private void OnMouseOver()
    {
        if (UIManager.instance != null && UIManager.instance.IsAnyPanelOpen())
        {
            return;
        }

        // Block any interactions if the game is over
        if (isGameOver) return;

        if (active)
        {
            if (Input.GetMouseButtonDown(0))
            {
                ClickedTile();
            }
            else if (Input.GetMouseButtonDown(1))
            {
                OnRightClick();
            }
        }
        else if (isRevealed() && Input.GetMouseButtonDown(0) && !isInteracted && !isInteractionLocked)
        {
            isInteractionLocked = true;
            ChangeToRandomSprite();
            gameManager.MoveObjectToTile(transform.position, this);
        }
    }

    public void ChangeToFinalSprite()
    {
        isInteracted = true;

        if (selectedRandomIndex >= 0 && selectedRandomIndex < presetSprites.Count)
        {
            spriteRenderer.sprite = presetSprites[selectedRandomIndex];
        }
    }

    public void ClickedTile()
    {
        if (active && !flagged)
        {
            active = false;
            if (isMine)
            {
                spriteRenderer.sprite = mineHitTile;
                ScoreManager.instance.PenalizeForMine();

                spriteRenderer.enabled = false;
                spriteRenderer.enabled = true;
                spriteRenderer.sprite = mineHitTile;
                MusicManager.instance.PlayMineHitSound();

                gameManager.MoveAllObjectsToTile(this);

                gameManager.GameOver(false);
            }
            else
            {
                if (mineCount >= 0 && mineCount < clickedTiles.Count)
                    spriteRenderer.sprite = clickedTiles[mineCount];
                else
                    spriteRenderer.sprite = clickedTiles[0]; // 或者用一个默认的
                MothQueenEventManager.instance.ReactToTileReveal(mineCount);

                if (mineCount == 0)
                {
                    gameManager.ClickNeighbours(this);
                }

                gameManager.CheckGameOver();
            }

            StatsManager.instance.playerStats.totalTilesRevealed++;
            StatsManager.instance.SavePlayerStats();
            UpdateStatsUIIfPanelOpen();
        }
    }

    private void ChangeToRandomSprite()
    {
        // Choose a random sprite from the list of randomSprites
        if (randomSprites.Count > 0)
        {
            selectedRandomIndex = Random.Range(0, randomSprites.Count);
            spriteRenderer.sprite = randomSprites[selectedRandomIndex];
        }
    }

    private bool isRevealed()
    {
        return !active && !flagged;
    }

    public void OnRightClick()
    {
        flagged = !flagged;
        if (flagged)
        {
            spriteRenderer.sprite = flaggedTile;
            gameManager.ChangeRemainingMines(-1);
            if (isMine)
            {
                StatsManager.instance.playerStats.correctlyFlaggedMines++;
                StatsManager.instance.SavePlayerStats();
            }
        }
        else
        {
            spriteRenderer.sprite = unclickedTile;
            gameManager.ChangeRemainingMines(1);
            if (isMine)
            {
                StatsManager.instance.playerStats.correctlyFlaggedMines--;
                StatsManager.instance.SavePlayerStats();
            }
        }

        UpdateStatsUIIfPanelOpen();
    }

    // Method to flag the tile if it's a mine (for game-over state)
    public void SetFlaggedIfMine()
    {
        if (isMine && !flagged)
        {
            flagged = true;
            spriteRenderer.sprite = flaggedTile;
        }
    }

    // Method to reveal the tile, used in scenarios like revealing the whole board
    public void RevealTile()
    {
        if (!active) return;

        active = false;

        if (isMine)
        {
            spriteRenderer.sprite = mineTile;
        }
        else
        {
            spriteRenderer.sprite = clickedTiles[mineCount];

        }
    }

    // Method to show the game-over state (e.g., show all mines, mark wrong flags)
    public void ShowGameOverState()
    {
        if (active)
        {
            active = false;
            if (isMine && !flagged)
            {
                // If mine and not flagged, show mine.
                spriteRenderer.sprite = mineTile;
            }
            else if (flagged && !isMine)
            {
                // If flagged incorrectly, show crossed-through mine
                spriteRenderer.sprite = mineWrongTile;
            }
        }
    }

    // Helper function to update the stats UI if the stats panel is currently open
    private void UpdateStatsUIIfPanelOpen()
    {
        if (UIManager.instance != null && UIManager.instance.statsPanel != null && UIManager.instance.statsPanel.activeSelf)
        {
            StatsUIManager statsUI = FindObjectOfType<StatsUIManager>();
            if (statsUI != null)
            {
                statsUI.UpdateStatsUI();
            }
        }
    }
    public void SetGameOverState()
    {
        isGameOver = true; // Set this to true to prevent any further interaction
        ShowGameOverState(); // Display the game-over state visuals if necessary
    }
    public void SetShapeSprites() {
    if (shapeType == ShapeType.Square) {
        unclickedTile = unclickedTileSquare;
        flaggedTile = flaggedTileSquare;
        clickedTiles = clickedTilesSquare;
        mineTile = mineTileSquare;
        mineWrongTile = mineWrongTileSquare;
        mineHitTile = mineHitTileSquare;
    } else {
        unclickedTile = unclickedTileHex;
        flaggedTile = flaggedTileHex;
        clickedTiles = clickedTilesHex;
        mineTile = mineTileHex;
        mineWrongTile = mineWrongTileHex;
        mineHitTile = mineHitTileHex;
    }
    }
}