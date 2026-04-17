
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject winPanel;
    private int brickCount;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (winPanel != null)
            winPanel.SetActive(false);
    }

    public void SetBrickCount(int count)
    {
        brickCount = count;
        Debug.Log("Total bricks: " + brickCount);
    }

    public void BrickDestroyed()
    {
        brickCount--;
        Debug.Log("Bricks left: " + brickCount);

        if (brickCount <= 0)
        {
            if (winPanel != null)
                winPanel.SetActive(true);

            Time.timeScale = 0f;
        }
    }
    public void LoseGame()
    {
        Debug.Log("You Lose!");
        Time.timeScale = 0f;
    }
}