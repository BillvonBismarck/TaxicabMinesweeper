using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MineGenerator : MonoBehaviour {
    public int width;
    public int height;
    public int totalMines;
    
    // Method to generate the mines
    public bool GenerateMines(HashSet<int> minePositions, int width, int height, int totalMines) {
        System.Random rand = new System.Random();
        int placementAttempts = 0;
        int maxPlacementAttempts = 1000;  // Limit to prevent infinite loop

        while (minePositions.Count < totalMines && placementAttempts < maxPlacementAttempts) {
            int randomPosition = rand.Next(0, width * height);  // Random position
            int randomRow = randomPosition / width;
            int randomCol = randomPosition % width;

            bool validPosition = IsValidMinePosition(randomRow, randomCol, minePositions, width, height);

            if (validPosition) {
                minePositions.Add(randomPosition);  // Place mine
            }

            placementAttempts++;

            // If too many failed attempts, return false for failure
            if (placementAttempts >= maxPlacementAttempts) {
                Debug.LogError("Failed to place mines after max attempts.");
                return false;
            }
        }

        return true;  // Successfully placed all mines
    }

    // Helper method to place mines with backtracking (same as before)
    private bool TryPlaceMinesWithBacktracking(HashSet<int> minePositions, int width, int height, int totalMines) {
        System.Random rand = new System.Random();
        int placementAttempts = 0;
        int maxPlacementAttempts = 500;

        while (minePositions.Count < totalMines && placementAttempts < maxPlacementAttempts) {
            int randomPosition = rand.Next(0, width * height);
            int randomRow = randomPosition / width;
            int randomCol = randomPosition % width;

            bool validPosition = IsValidMinePosition(randomRow, randomCol, minePositions, width, height);

            if (validPosition) {
                minePositions.Add(randomPosition);
            } else {
                placementAttempts++;
            }

            if (placementAttempts >= maxPlacementAttempts) {
                return false;  // Trigger retry
            }
        }

        return minePositions.Count == totalMines;
    }

    // Method to check the validity of mine placement
    private bool IsValidMinePosition(int randomRow, int randomCol, HashSet<int> minePositions, int width, int height) {
        foreach (int minePos in minePositions) {
            int mineRow = minePos / width;
            int mineCol = minePos % width;

            int manhattanDistance = Mathf.Abs(mineRow - randomRow) + Mathf.Abs(mineCol - randomCol);
            if (manhattanDistance <= 2) {
                return false;  // Invalid placement
            }
        }
        return true;  // Valid position
    }
}