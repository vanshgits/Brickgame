using UnityEngine;

public class BrickWallSpawner : MonoBehaviour
{
    public GameObject brickPrefab;
    public int rows = 5;
    public int columns = 8;
    public float spacingX = 1.3f;
    public float spacingY = 0.6f;
    public Vector2 startPosition = new Vector2(-4.5f, 3.5f);

    void Start()
    {
        SpawnWall();
        GameManager.Instance.SetBrickCount(rows * columns);
    }

    void SpawnWall()
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < columns; col++)
            {
                Vector2 spawnPos = new Vector2(
                    startPosition.x + col * spacingX,
                    startPosition.y - row * spacingY
                );

                Instantiate(brickPrefab, spawnPos, Quaternion.identity);
            }
        }
    }
}