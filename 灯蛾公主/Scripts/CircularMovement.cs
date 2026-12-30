using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CircularMovement : MonoBehaviour
{
    public SpriteRenderer spriteRenderer; // Reference to the SpriteRenderer component
    public List<Sprite> availableSprites = new List<Sprite>(); // List of 24 available sprites
    public float minSpeed = 0.75f; // Minimum speed for circular motion
    public float maxSpeed = 2f;    // Maximum speed for circular motion
    public float radius = 1f;

    private float speed;
    private Vector2 centerPosition;
    private float angle;
    private bool isMovingToTarget = false;
    void Start()
    {
        centerPosition = transform.position;

        // Randomly select a sprite from the available sprites
        if (availableSprites.Count > 0 && spriteRenderer != null)
        {
            int randomIndex = Random.Range(0, availableSprites.Count);
            spriteRenderer.sprite = availableSprites[randomIndex];
        }

        // Randomly set the speed within the given range
        speed = Random.Range(minSpeed, maxSpeed);
    }

    void Update()
    {
        // Only move in a circle if not currently moving toward a target
        if (!isMovingToTarget)
        {
            angle += speed * Time.deltaTime;
            float x = centerPosition.x + Mathf.Cos(angle) * radius;
            float y = centerPosition.y + Mathf.Sin(angle) * radius;
            transform.position = new Vector2(x, y);
        }
    }

    public void MoveToTarget(Vector2 targetPosition, Tile targetTile, float moveSpeed, bool playArrivalSound = true)
    {
        StopAllCoroutines();
        isMovingToTarget = true;
        StartCoroutine(MoveTo(targetPosition, targetTile, moveSpeed, playArrivalSound));
    }

    private IEnumerator MoveTo(Vector2 targetPosition, Tile targetTile, float moveSpeed, bool playArrivalSound)
    {
        while (Vector2.Distance(transform.position, targetPosition) > 0.1f)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
            yield return null;
        }

        if (playArrivalSound)
        {
            MusicManager.instance.PlayArrivalSound();
        }

        if (targetTile != null)
        {
            // 新增分数分配逻辑
            ScoreManager.instance.AddScoreForTileReveal(targetTile.mineCount); // 如需按格子分数，也可保留
            targetTile.ChangeToFinalSprite();
        }

        if (!GameManager.instance.isGameOver)
        {
            GameManager.instance.objectCounter.DecrementCount();
        }

        Destroy(gameObject);
        GameManager.instance.CheckGameOver();
    }
}